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
    -v:diag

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
    'Version="1.0.21.2" ProcessorArchitecture="x64"'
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

Write-Host "Packing APPX..."

& "$tools\makeappx.exe" pack `
    /d $layout `
    /p "$out\UwpOsu.appx" `
    /o

if ($LASTEXITCODE -ne 0) {
    throw "APPX packaging failed"
}

Write-Host "Signing APPX..."

& "$tools\signtool.exe" sign `
    /fd SHA256 `
    /sha1 $cert.Thumbprint `
    /s My `
    "$out\UwpOsu.appx"

if ($LASTEXITCODE -ne 0) {
    throw "APPX signing failed"
}

Get-ChildItem $out |
    Select-Object Name,Length |
    Format-Table

Write-Host "XBOX PACKAGE COMPLETED"
