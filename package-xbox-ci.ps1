$ErrorActionPreference = "Stop"

$root = Join-Path $PSScriptRoot "uwp-osu"
$layout = Join-Path $PSScriptRoot "xbox-layout"
$out = Join-Path $PSScriptRoot "xbox-output"

$kitRoot = "${env:ProgramFiles(x86)}\Windows Kits\10\bin"

$kit = Get-ChildItem $kitRoot -Directory |
    Where-Object {
        Test-Path "$($_.FullName)\x64\makeappx.exe"
    } |
    Sort-Object { [version]$_.Name } -Descending |
    Select-Object -First 1

if (-not $kit) {
    throw "Windows SDK packaging tools not found"
}

$tools = Join-Path $kit.FullName "x64"

Write-Host "Windows SDK: $tools"

Write-Host "Publishing NativeAOT..."

& msbuild "$root\UwpOsu.csproj" `
    -restore `
    -t:Publish `
    -p:Configuration=Release `
    -p:Platform=x64 `
    -p:XboxPort=true `
    -p:PublishAot=true `
    -p:SelfContained=true `
    -bl:publish-xbox.binlog `
    -v:minimal

if ($LASTEXITCODE -ne 0) {
    throw "NativeAOT publish failed"
}

$exe = Get-ChildItem "$root\bin" `
    -Recurse -Filter "UwpOsu.exe" |
    Where-Object {
        $_.Directory.Name -eq "publish"
    } |
    Select-Object -First 1

if (-not $exe) {
    throw "Published executable not found"
}

$publish = $exe.Directory.FullName
$bin = $exe.Directory.Parent.FullName

Write-Host "Publish directory: $publish"

Remove-Item $layout,$out -Recurse -Force `
    -ErrorAction SilentlyContinue

New-Item -ItemType Directory -Path $layout,$out |
    Out-Null

Copy-Item "$publish\*" $layout -Recurse -Force

Get-ChildItem $layout -Recurse -Filter "*.pdb" |
    Remove-Item -Force

Get-ChildItem $bin -Filter "*.xbf" |
    Copy-Item -Destination $layout -Force

$pri = Join-Path $bin "UwpOsu.pri"

if (-not (Test-Path $pri)) {
    throw "UWP resources PRI not found"
}

Copy-Item $pri "$layout\resources.pri" -Force

Copy-Item "$root\Assets" "$layout\Assets" `
    -Recurse -Force

$manifest = Get-Content `
    "$root\Package.appxmanifest" -Raw

$manifest = $manifest.Replace(
    '$targetnametoken$', 'UwpOsu'
)

$manifest = $manifest.Replace(
    'x-generate', 'en-US'
)

$manifest = $manifest.Replace(
    'Version="1.0.0.0"',
    'Version="1.0.22.0" ProcessorArchitecture="x64"'
)

$manifest | Set-Content `
    "$layout\AppxManifest.xml" -Encoding UTF8

Write-Host "Creating development certificate..."

$cert = New-SelfSignedCertificate `
    -Type Custom `
    -Subject "CN=OsuXboxDev" `
    -KeyUsage DigitalSignature `
    -KeyAlgorithm RSA `
    -KeyLength 2048 `
    -HashAlgorithm SHA256 `
    -CertStoreLocation "Cert:\CurrentUser\My" `
    -TextExtension @(
        "2.5.29.37={text}1.3.6.1.5.5.7.3.3",
        "2.5.29.19={text}"
    )

Export-Certificate `
    -Cert $cert `
    -FilePath "$out\OsuXboxDev.cer" |
    Out-Null


# V22 dual package infrastructure.
$editions = @(
    @{
        Folder = "Normal"
        Identity = "OsuXboxUwpOsu"
        DisplayName = "osu! Xbox V22"
        File = "osu-Xbox-V22-Controller-x64.appx"
        Experimental = $false
    },
    @{
        Folder = "Experimental"
        Identity = "ACTX.OsuXbox.Edge"
        DisplayName = "osu! Xbox V22 Experimental"
        File = "osu-Xbox-V22-Edge-Experimental-x64.appx"
        Experimental = $true
    }
)

$baseManifest = $manifest

foreach ($edition in $editions) {
    Write-Host "===== $($edition.Folder) EDITION ====="

    $editionOut = Join-Path $out $edition.Folder

    New-Item -ItemType Directory `
        -Path $editionOut -Force | Out-Null

    $editionManifest = $baseManifest.Replace(
        'Name="OsuXboxUwpOsu"',
        ('Name="' + $edition.Identity + '"')
    )

    $editionManifest = $editionManifest.Replace(
        'osu! (Xbox)',
        $edition.DisplayName
    )

    if ($edition.Experimental) {
        $editionManifest = $editionManifest.Replace(
            '04985feb-adb1-4ba5-b20f-0e3d779c9a20',
            '70e445a8-b2b7-4b52-99b5-ae783f9186b1'
        )
    }

    $editionManifest | Set-Content `
        "$layout\AppxManifest.xml" -Encoding UTF8

    $packagePath = Join-Path $editionOut $edition.File

    & "$tools\makeappx.exe" pack `
        /d $layout `
        /p $packagePath `
        /o

    if ($LASTEXITCODE -ne 0) {
        throw "APPX packaging failed: $($edition.Folder)"
    }

    & "$tools\signtool.exe" sign `
        /fd SHA256 `
        /sha1 $cert.Thumbprint `
        /s My `
        $packagePath

    if ($LASTEXITCODE -ne 0) {
        throw "APPX signing failed: $($edition.Folder)"
    }



    if ($env:GITHUB_ACTIONS -ne "true") {
        throw "Certificate trust setup requires GitHub Actions"
    }

    $certPath = "$out\OsuXboxDev.cer"

    if (-not (Test-Path $certPath)) {
        throw "Development certificate missing"
    }

    Write-Host "Registering development certificate in CI..."

    $certProcess = Start-Process `
        -FilePath "certutil.exe" `
        -ArgumentList @(
            "-f", "-user", "-addstore",
            "TrustedPeople", ('"' + $certPath + '"')
        ) `
        -NoNewWindow `
        -PassThru

    if (-not $certProcess.WaitForExit(30000)) {
        $certProcess.Kill()
        throw "CI certificate registration timed out"
    }

    if ($certProcess.ExitCode -ne 0) {
        throw "CI certificate registration failed"
    }

    Write-Host "CI certificate registration completed"

    Write-Host "Verifying APPX signature..."

    & "$tools\signtool.exe" verify `
        /pa `
        /v `
        $packagePath

    if ($LASTEXITCODE -ne 0) {
        throw "APPX signature verification failed: $($edition.Folder)"
    }

    Get-FileHash "$layout\UwpOsu.exe" -Algorithm SHA256 |
        Format-List |
        Out-File "$editionOut\Executable-SHA256.txt"

    Copy-Item "$out\OsuXboxDev.cer" `
        "$editionOut\OsuXboxDev.cer" -Force

    Get-FileHash $packagePath -Algorithm SHA256 |
        Format-List |
        Out-File "$editionOut\SHA256.txt"

    Write-Host "Package completed: $packagePath"
}

Get-ChildItem $out -Recurse -File |
    Select-Object Name,Length |
    Format-Table

Write-Host "V22 DUAL PACKAGE COMPLETED"
