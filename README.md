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

- USB mouse in pad mode: the console sends no mouse input while its own pointer is off, so hybrid pointer mode is used instead.
- Possible double A press (pad handler plus system pointer press), unconfirmed.

## Licence

`osu-aot/` is derived from ppy/osu and keeps its original licence (see `osu-aot/LICENCE`). osu! assets have their own licence terms, so check the upstream repository before redistributing builds.

## Credits

- **ppy / osu! Team** — Original osu! lazer and osu!framework development.
- **mareczek1113** — Original Xbox UWP port and foundation of this project.
- **ACTX Gaming (alan3games)** — Xbox UWP port reconstruction, maintenance, NativeAOT compatibility fixes, Direct3D 11 improvements, XAudio2 integration and Xbox input improvements.
- **Veldrid contributors** — Graphics abstraction layer.
- **Vortice.Windows contributors** — DirectX and XAudio2 bindings.

This is an unofficial community project and is not affiliated with ppy or Microsoft.

All original third-party copyright notices and licenses remain applicable.

---

<div align="center">

# 🎮 osu! Xbox — Development Progress

![Version](https://img.shields.io/badge/Version-V13-ff66aa?style=for-the-badge)
![Status](https://img.shields.io/badge/Status-Experimental-orange?style=for-the-badge)
![Platform](https://img.shields.io/badge/Xbox-Series_S%2FX-107C10?style=for-the-badge&logo=xbox)
![Architecture](https://img.shields.io/badge/Architecture-x64-blue?style=for-the-badge)

![DirectX](https://img.shields.io/badge/Graphics-Direct3D_11-purple?style=flat-square)
![Audio](https://img.shields.io/badge/Audio-XAudio2-blue?style=flat-square)
![NativeAOT](https://img.shields.io/badge/Compiler-NativeAOT-512BD4?style=flat-square)
![Termux](https://img.shields.io/badge/Developed_with-Termux-black?style=flat-square)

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

## 🧩 Feature Compatibility

| Feature | Status |
|:---|:---:|
| Application startup | 🟢 Working |
| Direct3D 11 rendering | 🟢 Working |
| XAudio2 audio | 🟢 Working |
| Xbox controller | 🟢 Working |
| User authentication | 🟢 Working |
| Online chat | 🟢 Working |
| USB keyboard | 🟡 Testing |
| USB mouse | 🟡 Experimental |
| OSZ beatmap imports | 🟡 Partial |
| OSK skin imports | 🟡 Testing |
| Live file imports | 🟡 Experimental |
| Online beatmap catalogue | 🟡 In development |
| Gameplay stability | 🟡 In development |
| Game modifiers | 🟡 In development |
| Multiplayer | ⚪ Untested |
| Official score submission | 🔴 Unavailable |

## 🚀 Development Roadmap

- [x] Reconstruct UWP application
- [x] NativeAOT compilation
- [x] Direct3D 11 rendering
- [x] XAudio2 audio backend
- [x] Xbox controller integration
- [x] Online authentication
- [x] Online chat
- [ ] Stable USB mouse support
- [ ] Stable live beatmap imports
- [ ] Fully functional beatmap catalogue
- [ ] Freeze-free gameplay
- [ ] Multiplayer compatibility testing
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
| Development environment | Android / Termux |

## ⚠️ Experimental Software

V13 introduces experimental fixes that require validation
on physical Xbox hardware.

This project is an unofficial port and is not affiliated
with ppy or the official osu! development team.

---

<div align="center">

### 💻 Developed by ACTX Gaming

Original Xbox port by **mareczek1113**

![Made with](https://img.shields.io/badge/Made_with-Passion-ff66aa?style=for-the-badge)
![Development](https://img.shields.io/badge/Development-Active-success?style=for-the-badge)

**One build closer to stability.**

</div>

