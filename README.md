# osu! on Xbox (Dev Mode)

Work in progress: a port of [osu!](https://github.com/ppy/osu) to Xbox Dev Mode, built as a .NET 10 Native AOT UWP app.

**Status:** experimental alpha (V20). The port runs on physical Xbox hardware in Dev Mode. USB mouse support, NativeAOT compatibility and online gameplay remain under development. Not tested on retail mode (and not expected to work there).

## Layout

| Path | What it is |
| --- | --- |
| `uwp-osu/` | The UWP app: entry point, Xbox input handling, settings pages, AOT trimmer root files |
| `osu-aot/` | A patched copy of the osu! source that `uwp-osu` builds against |
| `package-uwp.ps1` | Publishes the app and builds the `.appx` (optionally installs it) |
| `patch_*.ps1` | Scripts that apply the patches to `osu-aot` and the app |
| `gen_*.ps1` | Scripts that generate the trimmer root files and enum dropdown code |
| `run-build22.ps1` | Example of how a build is started |

## Building

Requirements: Windows with the .NET 10 SDK, the Windows 10 SDK (26100) and the Visual Studio C++ build tools (Native AOT needs the linker).

```powershell
.\package-uwp.ps1 -Project uwp-osu -Name UwpOsu -Install -Extra @('-p:XboxPort=true')
```

A full Native AOT build takes roughly 10 to 20 minutes. The package ends up in `uwp-osu\out\UwpOsu.appx`. Install it on the console through Device Portal and set it to "Game".

## Settings added for Xbox

- Settings > Input > Xbox pad: pointer mode, "Menu button pauses"
- Settings > Input > Mouse: separate section and speed for a USB mouse

## Known issues

- Physical USB mouse input remains unresolved.
- Cursor stability requires further hardware testing.
- Audio recovery has been implemented; long-session stability requires further testing.
- Multiplayer room creation and joining remain unresolved.
- Binary shader cache restoration requires further regression testing.
- GameInput initialization is experimental in V20.
- Official score submission and real-time multiplayer remain unresolved.
- See the historical V15 section and V20 development notes for technical details.

## Licence

`osu-aot/` is derived from ppy/osu and keeps its original licence (see `osu-aot/LICENCE`). osu! assets have their own licence terms, so check the upstream repository before redistributing builds.

## Credits

- **ppy / osu! Team** — Original osu! lazer and osu!framework development.
- **mareczek1113** — Original Xbox UWP port and foundation of this project.
- **ACTX (alan3games)** — Xbox UWP port reconstruction, maintenance, NativeAOT compatibility fixes, Direct3D 11 improvements, XAudio2 integration and Xbox input improvements.
- **Veldrid contributors** — Graphics abstraction layer.
- **Vortice.Windows contributors** — DirectX and XAudio2 bindings.

This is an unofficial community project and is not affiliated with ppy or Microsoft.

All original third-party copyright notices and licenses remain applicable.

---

<div align="center">

# 🎮 osu! Xbox — Development Progress

![Version](https://img.shields.io/badge/Version-V20-ff66aa?style=for-the-badge)
![Status](https://img.shields.io/badge/Status-Experimental-orange?style=for-the-badge)
![Platform](https://img.shields.io/badge/Xbox-Series_S%2FX-107C10?style=for-the-badge&logo=xbox)
![Architecture](https://img.shields.io/badge/Architecture-x64-blue?style=for-the-badge)

![DirectX](https://img.shields.io/badge/Graphics-Direct3D_11-purple?style=flat-square)
![Audio](https://img.shields.io/badge/Audio-XAudio2-blue?style=flat-square)
![NativeAOT](https://img.shields.io/badge/Compiler-NativeAOT-512BD4?style=flat-square)

### Bringing osu! lazer to Xbox

**Developed on Android. Built in the cloud. Tested on Xbox.**

</div>

---

## 📊 Development History

| Build | Development progress |
|:---:|:---|
| V1 | Initial UWP package reconstruction |
| V2 | AppContainer compatibility improvements |
| V3 | NativeAOT startup diagnostics |
| V4 | COM interoperability and input configuration |
| V5 | Native graphics interoperability fixes |
| V6 | SwapChain and framebuffer diagnostics |
| V7 | Direct3D 11 initialization improvements |
| V8 | Render resolution and framebuffer fixes |
| V9 | NativeAOT graphics structure improvements |
| V10 | Functional graphical startup |
| V11 | Functional XAudio2 audio, controller and online login |
| V12 | Hybrid cursor and startup beatmap imports |
| V13 | Live imports, JSON compatibility and USB mouse improvements |
| V14 | Online catalogue and beatmap downloads fixed. NativeAOT JSON and HUD improvements. USB mouse and gameplay stability remain unresolved. |
| V15 | HUD reflection fixes, pointer improvements and partial gameplay support. Audio mixer and multiplayer serialization issues identified. |
| V16 | NativeAOT MessagePack protocol, audio recovery, automatic input selection, FPS, frametime and memory diagnostics. |
| V17 | Controller bindings for multiple rulesets, binary shader cache, keyboard diagnostics and UI synchronization. |
| V18 | Native USB diagnostics, SQLite synchronization, database integrity checks, MessagePack AOT fixes and ranked play models. |
| V19 | Static MessagePack formatters, native GameInput library detection and client version diagnostics. |
| V20 | Experimental native GameInput initialization, HRESULT diagnostics and APPX version 1.0.20.0. |

## 🧩 Feature Compatibility

| Feature | Status |
|:---|:---:|
| Application startup | 🟢 Working in recent tests |
| Direct3D 11 rendering | 🟢 Working |
| XAudio2 initialization | 🟢 Working |
| Music playback | 🟡 Improved; stability testing |
| In-game sound effects | 🟡 Audio recovery implemented |
| Xbox controller | 🟢 Working |
| osu! controller bindings | 🟢 Implemented |
| osu!taiko controller bindings | 🟡 Implemented; testing |
| osu!catch controller bindings | 🟡 Implemented; testing |
| osu!mania controller bindings | 🟡 Implemented; testing |
| Automatic input selection | 🟡 Implemented; testing |
| GameInput library detection | 🟢 Confirmed in V19 |
| GameInput native initialization | 🟡 Experimental in V20 |
| USB keyboard | 🟡 Functional input; further testing |
| USB mouse movement | 🔴 GameInput investigation |
| USB mouse clicks | 🔴 Native backend pending |
| Cursor stability | 🟡 Testing |
| Account authentication | 🟢 Working |
| User profiles | 🟢 Working |
| Online chat | 🟢 Working |
| Global rankings | 🟢 Working |
| Beatmap leaderboards | 🟡 JSON compatibility issues |
| Beatmap catalogue | 🟢 Working |
| Beatmap search | 🟢 Working |
| Direct beatmap downloads | 🟢 Working |
| Manual OSZ imports | 🟢 Working |
| Live OSZ imports | 🟢 Working |
| OSK skin imports | ⚪ Unverified |
| Game modifiers | 🟢 Working |
| Item store | 🟢 Reported working |
| Solo gameplay | 🟡 Partially working |
| Pause and retry | 🟢 Working |
| Complete gameplay | ⚪ Pending verification |
| Results screen | ⚪ Further verification required |
| Multiplayer connection | 🟢 Working |
| Multiplayer room listing | 🟢 Working |
| Multiplayer room creation | 🔴 Broken |
| Joining multiplayer rooms | 🔴 Reported failure |
| Multiplayer gameplay | ⚪ Unverified |
| Real-time spectating | 🟡 Compatibility issues |
| Official score submission | 🔴 Unavailable |
| SQLite cache synchronization | 🟢 Implemented |
| SQLite integrity validation | 🟢 Implemented |
| NativeAOT MessagePack formatters | 🟡 Compatibility testing |
| Audio recovery | 🟡 Implemented |
| FPS and frametime diagnostics | 🟢 Working |
| Memory monitoring | 🟢 Working |
| Shader compilation | 🟢 Working |
| Shader cache restoration | 🟡 Binary cache implemented |
| Black screen prevention | 🟡 Startup diagnostics implemented |

## 🚀 Development Roadmap

- [x] Reconstruct UWP application
- [x] NativeAOT compilation
- [x] Direct3D 11 rendering
- [x] XAudio2 audio backend
- [x] Xbox controller integration
- [x] Online authentication
- [x] Online chat
- [x] Online beatmap catalogue
- [x] Direct beatmap downloads
- [x] Manual and live OSZ imports
- [x] Multiplayer server connection
- [x] Multiplayer room listing
- [x] Audio recovery implementation
- [x] Automatic input selection
- [x] Controller bindings for multiple rulesets
- [x] Binary shader cache implementation
- [x] SQLite synchronization and integrity validation
- [x] FPS, frametime and memory diagnostics
- [x] GameInput library detection
- [ ] Validate GameInput initialization on Xbox
- [ ] Implement native GameInput mouse backend
- [ ] Validate physical mouse movement, buttons and wheel
- [ ] Stable USB mouse support
- [ ] Stable audio playback
- [ ] Freeze-free gameplay
- [ ] Multiplayer room creation and joining
- [ ] Performance optimization
- [ ] First stable beta release

## ⚙️ Technical Specifications

| Component | Technology |
|:---|:---|
| Target platform | Xbox Series S/X |
| Application model | UWP |
| Runtime | .NET 10 |
| Architecture | x86-64 |
| Compiler | NativeAOT |
| Graphics API | Direct3D 11 |
| Audio API | XAudio2 |
| Build system | GitHub Actions |
| Package format | APPX |
| Package version | 1.0.20.0 |
| Input APIs | Windows.Gaming.Input / UWP |
| Experimental input API | GameInput |
| Database | Realm / SQLite |
| Network serialization | MessagePack / SignalR |
| Shader cache | Custom binary cache |

## ⚠️ Experimental Software

V20 introduces experimental native GameInput initialization. Previous builds introduced audio recovery, controller improvements, binary shader caching, database synchronization and NativeAOT compatibility fixes. Physical USB mouse input and official real-time multiplayer remain unresolved.

This project is an unofficial port and is not affiliated
with ppy or the official osu! development team.

---

## 🚀 V20 — Native GameInput & Xbox Compatibility

![Version](https://img.shields.io/badge/Version-V20-ff66aa)
![Status](https://img.shields.io/badge/Status-Experimental_Alpha-orange)
![Platform](https://img.shields.io/badge/Platform-Xbox_Series_X%7CS-107C10)
![GameInput](https://img.shields.io/badge/GameInput-Experimental-yellow)
![DirectX](https://img.shields.io/badge/Graphics-Direct3D_11-purple)
![Audio](https://img.shields.io/badge/Audio-XAudio2-blue)

> [!WARNING]
> V20 is an experimental development build.
> Native GameInput initialization requires hardware validation.
> Physical USB mouse support is not yet functional.

### 🆕 Development Improvements

#### 🔊 Audio — V16+

- XAudio2 recovery mechanisms.
- Improved audio diagnostics.
- Audio mixer stability improvements.
- Recovery monitoring during gameplay.

#### 🎮 Input — V16–V20

- Automatic controller and mouse input selection.
- Independent controller and mouse button states.
- Configurable controller pointer speed and deadzone.
- Trigger hysteresis and redundant input filtering.
- Controller bindings for osu!, osu!taiko, osu!catch and osu!mania.
- Keyboard input diagnostics.
- Expanded native USB input diagnostics.
- Experimental GameInput initialization.

#### 🎨 Graphics & Performance

- Direct3D 11 rendering.
- Binary shader cache implementation.
- Shader cache integrity validation.
- FPS and average frametime monitoring.
- Memory usage and application memory limit monitoring.
- Frame presentation and freeze diagnostics.
- Approximately 120 FPS observed in recent hardware diagnostics; performance varies by scene.

#### 💾 Database & Beatmaps

- Shared SQLite metadata download synchronization.
- Independent temporary files for database downloads.
- Database integrity validation before replacement.
- Improved database replacement synchronization.
- Preserved direct beatmap downloads.
- Preserved manual and live OSZ imports.

#### 🌐 NativeAOT & Online Compatibility

- Custom MessagePack protocol compatibility improvements.
- Static generic MessagePack formatters.
- Additional NativeAOT reflection metadata.
- Ranked play division models.
- Client version and hash diagnostics.
- Online functionality remains subject to official server compatibility and authorization.

### 🖱️ GameInput Development Status

| Component | Status |
|:---|:---:|
| GameInput.dll detection | 🟢 Confirmed in V19 |
| GameInputCreate export detection | 🟢 Confirmed in V19 |
| Native initialization code | 🟢 Implemented in V20 |
| HRESULT diagnostics | 🟢 Implemented |
| Initialization on physical Xbox | 🟡 Pending validation |
| Native interface verification | 🟡 In progress |
| Physical mouse movement | 🔴 Unresolved |
| Physical mouse buttons | 🔴 Unresolved |
| Mouse wheel | ⚪ Pending |
| Native reference cleanup | ⚪ Pending |

### ⚙️ Available Pointer Modes

| Mode | Purpose |
|:---|:---|
| auto | Automatic input selection (default) |
| pad | Controller-driven cursor |
| hybrid | Controller and raw pointer input |
| system | System pointer |
| usb | Experimental USB input |
| usb-native | Experimental native pointer configuration |
| usb-visible | Experimental visible system pointer |
| usb-raw-native | Experimental raw input configuration |

Pointer modes are configured through `pointer.txt` in the application's local storage.

Experimental USB modes do not guarantee physical mouse compatibility.

### 🎯 V20 Development Roadmap

- [x] Detect the native GameInput library.
- [x] Detect the GameInputCreate export.
- [x] Implement experimental native initialization.
- [ ] Validate GameInput initialization on physical Xbox hardware.
- [ ] Verify the native interface and reference lifecycle.
- [ ] Implement native mouse movement.
- [ ] Implement mouse buttons and scrolling.
- [ ] Validate controller and keyboard compatibility.
- [ ] Continue performance and stability testing.
- [ ] Investigate official multiplayer compatibility.
- [ ] Prepare the first stable beta release.

### 📈 V20 Hardware Testing

| Component | Result |
|:---|:---:|
| Direct3D 11 | 🟢 Passed in previous builds |
| Audio initialization | 🟢 Passed |
| Audio stability | 🟡 Improved; further testing |
| Xbox controller | 🟢 Passed |
| USB keyboard | 🟡 Testing |
| Physical USB mouse | 🔴 Unresolved |
| GameInput library detection | 🟢 Passed in V19 |
| GameInputCreate export | 🟢 Passed in V19 |
| GameInput initialization | ⚪ Pending V20 testing |
| Online authentication | 🟢 Previously passed |
| Beatmap downloads | 🟢 Passed |
| Live OSZ imports | 🟢 Passed |
| SQLite integrity validation | 🟢 Passed |
| Solo gameplay | 🟡 Partial |
| Multiplayer room listing | 🟢 Previously passed |
| Multiplayer room creation | 🔴 Unresolved |
| Multiplayer room joining | 🔴 Reported failure |
| Shader cache restoration | 🟡 Further testing |
| Complete V20 hardware validation | ⚪ Pending |

### 💾 Memory Diagnostics

| Metric | Value |
|:---|:---:|
| Initial recorded memory | Pending V20 testing |
| Peak recorded memory | Pending V20 testing |
| Application memory limit | Pending V20 verification |
| Peak memory utilization | Pending V20 testing |
| Out-of-memory events | Pending V20 testing |

### ⚡ Performance Diagnostics

| Metric | Value |
|:---|:---:|
| Previously observed FPS | Approximately 120 FPS |
| Average FPS | Pending V20 testing |
| Median FPS | Pending V20 testing |
| Average frametime | Pending V20 testing |
| Maximum frametime | Pending V20 testing |
| Performance samples | Pending V20 testing |
| Audio recovery events | Pending V20 testing |
| Shader cache hits | Pending V20 testing |
| Shader cache misses | Pending V20 testing |
| Gameplay freezes | Pending V20 testing |

> [!NOTE]
> Hardware results marked as passed refer to previous builds unless explicitly identified as V20.
> These observations do not represent an overall stability percentage.
> V20 measurements will be updated after hardware testing.

### 📦 Build Information

| Component | Value |
|:---|:---|
| Development version | V20 |
| APPX version | 1.0.20.0 |
| Source commit | ac97aaf |
| Platform | Xbox Series S/X Dev Mode |
| Architecture | x64 |
| Runtime | .NET 10 NativeAOT |
| Graphics | Direct3D 11 |
| Audio | XAudio2 |
| CI environment | Windows 2025 / GitHub Actions |

> [!NOTE]
> Implemented features are not necessarily fully validated.
> V20 hardware results will be documented after testing.
> The V15 section below is retained as a historical development record.

---

## 📊 V19 — Hardware Testing Report

![Version](https://img.shields.io/badge/Version-V19-blue)
![Status](https://img.shields.io/badge/Status-Hardware_Tested-orange)
![FPS](https://img.shields.io/badge/Median_FPS-120.04-brightgreen)
![Memory](https://img.shields.io/badge/Peak_RAM-527_MB-blue)
![Audio](https://img.shields.io/badge/Audio_Recoveries-0-brightgreen)
![Sessions](https://img.shields.io/badge/Test_Sessions-7-purple)

### 📈 V19 Hardware Testing

| Component | Result |
|:---|:---:|
| Application startup | 🟢 7/7 initialized |
| Direct3D 11 | 🟢 7/7 initialized |
| XAudio2 | 🟢 7/7 initialized |
| Audio stability | 🟢 No recovery attempts recorded |
| Xbox controller | 🟢 Working |
| USB keyboard | 🟡 Further testing |
| Physical USB mouse | 🔴 Failed |
| GameInput.dll detection | 🟢 7/7 passed |
| GameInputCreate export | 🟢 7/7 passed |
| Native GameInput initialization | ⚪ Introduced in V20 |
| Shader cache restoration | 🟢 Confirmed |
| SQLite download synchronization | 🟢 Passed |
| SQLite database integrity | 🟢 Passed |
| OSZ import | 🟢 Passed |
| Live OSZ service | 🟢 Initialized |
| Online resource downloads | 🟢 Passed |
| Online authentication | ⚪ Not tested in these sessions |
| Solo gameplay | 🟡 Further testing |
| MessagePack NativeAOT | 🟡 Online validation pending |
| Multiplayer room creation | 🔴 Previously unresolved |
| Multiplayer room joining | 🔴 Previously unresolved |
| Official score submission | 🔴 Previously unavailable |

### 💾 V19 Memory Diagnostics

| Metric | Value |
|:---|:---:|
| First recorded startup memory | 31 MB |
| Startup memory range | 31–33 MB |
| Peak recorded memory | 527 MB |
| Application memory limit | 5120 MB |
| Peak memory utilization | 10.29% |
| Remaining memory at peak | 4593 MB |
| Memory samples | 221 |

![Memory utilization](https://img.shields.io/badge/Memory_Utilization-10.29%25-brightgreen)

### ⚡ V19 Performance Diagnostics

| Metric | Value |
|:---|:---:|
| Average FPS | 116.85 |
| Median FPS | 120.04 |
| Maximum sampled FPS | 120.63 |
| Minimum sampled FPS | 22.64 |
| Average frametime | 8.91 ms |
| Median frametime | 8.33 ms |
| Maximum sampled average frametime | 44.17 ms |
| Active performance samples | 205 |
| Audio diagnostic samples | 228 |
| Audio recovery attempts | 0 |
| Hardware test sessions | 7 |
| Audio sample rate | 48000 Hz |
| Audio format | Stereo Float32 |

### 📉 Historical Memory Comparison

| Metric | V15 | V19 |
|:---|:---:|:---:|
| Peak recorded memory | 1347 MB | 527 MB |
| Application memory limit | 5120 MB | 5120 MB |
| Peak memory utilization | 26.3% | 10.29% |

The observed peak memory was 60.88% lower in V19.
The workloads and test conditions were not identical.

### 🔍 Technical Findings

- GameInput.dll was successfully loaded in all seven sessions.
- The GameInputCreate export was detected in all seven sessions.
- Physical USB mouse input remains unresolved.
- Shader restoration from the binary cache was confirmed.
- SQLite metadata integrity validation passed.
- Shared metadata downloads were successfully reused.
- The OSZ import completed successfully.
- No audio recovery attempts were recorded.
- Public online resources were successfully downloaded.
- Authentication and real-time multiplayer were not validated in these sessions.
- V19 client version and hash fallback diagnostics were recorded.

> [!NOTE]
> These results are based on seven V19 hardware sessions.
> FPS averages include active startup and loading samples.
> Inactive performance samples are excluded.
> Maximum FPS and frametime values represent sampled intervals,
> not individual frames.
> The results do not represent an overall stability percentage.
> V20 native GameInput initialization remains under development.

---

<details>
<summary>📚 Historical V15 Report & V16 Roadmap</summary>

## 🚀 V15 — Gameplay, Input & Online Compatibility

![Version](https://img.shields.io/badge/Version-V15-blue)
![Status](https://img.shields.io/badge/Status-Experimental_Alpha-orange)
![Platform](https://img.shields.io/badge/Platform-Xbox_Series_X%7CS-107C10)

> [!WARNING]
> V15 is an experimental alpha build.
> Not recommended for daily use or competitive gameplay.

### 🆕 Major Improvements

- Added NativeAOT reflection roots for gameplay HUD components.
- Improved pointer input handling.
- Added dedicated USB pointer mode.
- Improved controller and mouse input separation.
- Added detailed mouse button diagnostics.
- Achieved partial solo gameplay on physical Xbox hardware.
- Preserved online authentication and chat.
- Preserved beatmap catalogue and downloads.
- Preserved manual and live OSZ imports.
- Verified multiplayer server connection and room listing.
- Identified audio mixer and multiplayer compatibility issues.

### 📊 Compatibility Status

| Feature | Status |
|:---|:---:|
| Application startup | 🟡 Intermittent issues |
| Direct3D 11 rendering | 🟢 Working |
| XAudio2 initialization | 🟢 Working |
| Music playback | 🟡 Partially working |
| In-game sound effects | 🟡 Stability issues |
| Xbox controller | 🟢 Working |
| USB keyboard | 🟡 Testing |
| USB mouse movement | 🔴 Broken |
| USB mouse clicks | 🔴 Unresolved |
| Cursor stability | 🟡 Testing |
| Account authentication | 🟢 Working |
| User profiles | 🟢 Working |
| Online chat | 🟢 Working |
| Global rankings | 🟢 Working |
| Beatmap leaderboards | 🟡 JSON compatibility issues |
| Beatmap catalogue | 🟢 Working |
| Beatmap search | 🟢 Working |
| Direct beatmap downloads | 🟢 Working |
| Manual OSZ imports | 🟢 Working |
| Live OSZ imports | 🟢 Working |
| OSK skin imports | ⚪ Unverified |
| Game modifiers | 🟢 Working |
| Item store | 🟢 Reported working |
| Solo gameplay | 🟡 Partially working |
| Pause and retry | 🟢 Working |
| Complete gameplay | ⚪ Pending verification |
| Results screen | ⚪ Pending V15 verification |
| Multiplayer connection | 🟢 Working |
| Multiplayer room listing | 🟢 Working |
| Multiplayer room creation | 🔴 Broken |
| Joining multiplayer rooms | 🔴 Reported failure |
| Multiplayer gameplay | ⚪ Unverified |
| Real-time spectating | 🟡 Compatibility issues |
| Official score submission | 🔴 Unavailable |
| Shader compilation | 🟢 Working |
| Shader cache restoration | 🔴 Broken |
| Black screen prevention | 🔴 Unresolved |

### 🐛 Known Issues

#### 🔊 Audio

- `SampleChannelSDL.Mix()` can throw an `IndexOutOfRangeException`.
- The exception terminates the XAudio2 audio worker.
- Music and sound effects stop.
- The gameplay clock may stop while the interface remains responsive.
- Subsequent beatmaps can remain affected until restart.

#### 🖱️ USB Mouse

- Physical USB mouse movement remains broken.
- USB mouse buttons require further investigation.
- Raw pointer events are recorded, but their physical device origin is unverified.
- Available pointer modes: `hybrid`, `usb`, `system` and `pad`.

#### 🌐 Multiplayer

- Server connection and room listing work.
- Room creation fails with a MessagePack serialization exception.
- Joining existing rooms has also been reported as failing.
- SignalR and NativeAOT compatibility require further investigation.
- Official server restrictions may also apply.

**Reported exception:**

`MessagePackWriter/Reader overload is not supported in MessagePackSerializer.NonGenerics.`

#### 🎨 Graphics

- Shader cache restoration fails when deserializing `Veldrid.SPIRV.SpirvReflection`.
- Shader recompilation works as a fallback.
- Intermittent startup black screens remain under investigation.

#### 📡 Online API

- Some beatmap leaderboard requests fail when deserializing `APIMod`, including Hidden (HD).
- SQLite metadata cache initialization errors remain under investigation.
- Official score submission is unavailable.

### 🎯 V16 Development Roadmap

- [ ] Fix audio mixer array bounds.
- [ ] Prevent audio worker termination.
- [ ] Implement audio recovery.
- [ ] Restore physical USB mouse movement.
- [ ] Restore USB mouse clicks.
- [ ] Improve cursor stability.
- [ ] Resolve MessagePack NativeAOT compatibility.
- [ ] Investigate multiplayer room creation and joining.
- [ ] Investigate real-time spectating.
- [ ] Fix APIMod JSON deserialization.
- [ ] Restore shader cache compatibility.
- [ ] Improve startup stability.
- [ ] Add per-scene RAM monitoring.
- [ ] Add FPS and frametime diagnostics.
- [ ] Add gameplay freeze detection.
- [ ] Improve audio and crash diagnostics.
- [ ] Investigate SQLite initialization.
- [ ] Preserve online downloads and manual OSZ imports.

### 📈 V15 Hardware Testing

| Component | Result |
|:---|:---:|
| Direct3D 11 | 🟢 Passed |
| Audio initialization | 🟢 Passed |
| Audio stability | 🔴 Failed |
| Xbox controller | 🟢 Passed |
| Physical USB mouse | 🔴 Failed |
| Online authentication | 🟢 Passed |
| Beatmap downloads | 🟢 Passed |
| Live OSZ imports | 🟢 Passed |
| Solo gameplay | 🟡 Partial |
| Multiplayer room listing | 🟢 Passed |
| Multiplayer room creation | 🔴 Failed |
| Multiplayer room joining | 🔴 Reported failure |

### 💾 Memory Diagnostics

| Metric | Value |
|:---|---:|
| Initial recorded memory | 237 MB |
| Peak recorded memory | 1,347 MB |
| Memory limit | 5,120 MB |
| Peak memory utilization | 26.3% |

No out-of-memory condition was identified in the analyzed audio-related gameplay failure.

> [!NOTE]
> These results represent hardware testing observations, not an overall stability percentage.

---

</details>

---

<p align="center">
  <b>Port by ACTX</b><br>
  Based in part on the original Xbox UWP port by mareczek1113.
</p>
