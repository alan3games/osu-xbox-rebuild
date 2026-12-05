# osu! on Xbox (Dev Mode)

Work in progress: a port of [osu!](https://github.com/ppy/osu) to Xbox Dev Mode, built as a .NET 10 Native AOT UWP app.

**Status:** experimental. It runs on a console in Dev Mode, but input and stability are still being worked on. Not tested on retail mode (and not expected to work there).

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
- Audio mixer exceptions can interrupt gameplay.
- Multiplayer room creation and joining remain unresolved.
- Shader cache restoration has NativeAOT compatibility issues.
- See the V15 known issues section for technical details.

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

![Version](https://img.shields.io/badge/Version-V15-ff66aa?style=for-the-badge)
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

## 🧩 Feature Compatibility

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

## ⚠️ Experimental Software

V15 introduces gameplay and input improvements validated on physical Xbox hardware. Audio, USB mouse and multiplayer compatibility remain under development.

This project is an unofficial port and is not affiliated
with ppy or the official osu! development team.

---

<div align="center">

### 💻 Port by ACTX

Based in part on the original Xbox UWP port by **mareczek1113**.



</div>


---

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

<p align="center">
  <b>Port by ACTX</b><br>
  Based in part on the original Xbox UWP port by mareczek1113.
</p>
