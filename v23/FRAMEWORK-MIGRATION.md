# V23 framework migration - stage 2

Target: osu-framework 2026.1117.0 (932a5529e34eb8a0f993d51f3c3d501faf921055).
Comparison reference: 2026.1019.0 (06e28ecb30f9136304a4cd8889550884bf05a346), not a proven original base.
Existing Xbox-specific paths and modifications are retained unless cleanly merged. XAudio2 and local Veldrid are preserved.
NativeLibs reference updated to official 2026.1113.0-nativelibs; restore and Xbox compatibility not yet verified.

## Direct changes (28)
- osu.Framework.Android/arm64-v8a/libbassmix.so
- osu.Framework.Android/armeabi-v7a/libbassmix.so
- osu.Framework.Android/x86/libbassmix.so
- osu.Framework.NativeLibs/runtimes/linux-arm64/native/libbassmix.so
- osu.Framework.NativeLibs/runtimes/linux-x64/native/libbassmix.so
- osu.Framework.NativeLibs/runtimes/linux-x86/native/libbassmix.so
- osu.Framework.NativeLibs/runtimes/osx/native/libbassmix.dylib
- osu.Framework.NativeLibs/runtimes/win-arm64/native/bassmix.dll
- osu.Framework.NativeLibs/runtimes/win-x64/native/bassmix.dll
- osu.Framework.NativeLibs/runtimes/win-x86/native/bassmix.dll
- osu.Framework.Tests/Visual/Containers/TestSceneCompositeDrawable.cs
- osu.Framework.Tests/Visual/Drawables/TestSceneDelayedLoadUnloadWrapper.cs
- osu.Framework.Tests/Visual/UserInterface/TestSceneMarkdownContainer.cs
- osu.Framework.iOS/runtimes/ios/native/bassmix.xcframework/Info.plist
- osu.Framework.iOS/runtimes/ios/native/bassmix.xcframework/ios-arm64_armv7_armv7s/bassmix.framework/Info.plist
- osu.Framework.iOS/runtimes/ios/native/bassmix.xcframework/ios-arm64_armv7_armv7s/bassmix.framework/bassmix
- osu.Framework.iOS/runtimes/ios/native/bassmix.xcframework/ios-arm64_i386_x86_64-simulator/bassmix.framework/Info.plist
- osu.Framework.iOS/runtimes/ios/native/bassmix.xcframework/ios-arm64_i386_x86_64-simulator/bassmix.framework/_CodeSignature/CodeResources
- osu.Framework.iOS/runtimes/ios/native/bassmix.xcframework/ios-arm64_i386_x86_64-simulator/bassmix.framework/bassmix
- osu.Framework/Graphics/Containers/CircularContainer.cs
- osu.Framework/Graphics/Containers/CompositeDrawable.cs
- osu.Framework/Graphics/Containers/Markdown/Footnotes/MarkdownFootnoteLink.cs
- osu.Framework/Graphics/Containers/Markdown/MarkdownTable.cs
- osu.Framework/Graphics/Containers/Markdown/MarkdownTableCell.cs
- osu.Framework/Graphics/Drawable.cs
- osu.Framework/Platform/SDL3/SDL3Window.Input.cs
- osu.Framework/Platform/SDL3/SDL3Window.Windowing.cs
- osu.Framework/Platform/SDL3/SDL3Window.cs

## Clean merges (1)
- osu.Framework/Threading/AudioThread.cs

## Manual integrations (1)
- osu.Framework/osu.Framework.csproj

## Pending conflicts (0)

## Excluded metadata (0)

No APPX compilation or Xbox runtime test performed. No latency improvement is claimed.
