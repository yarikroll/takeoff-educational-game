<p align="center">
  <img src="docs/images/banner.png" alt="takeoff-educational-game banner" width="100%">
  <br>
  <img src="docs/images/logo.png" alt="takeoff-educational-game logo" width="112">
</p>

<h1 align="center">takeoff-educational game</h1>

<p align="center">A SimplePlanes flight-school add-on that teaches takeoff decisions through interactive lessons and runway challenges.</p>

<p align="center">
  <a href="https://github.com/yarikroll/takeoff-educational-game/actions/workflows/ci.yml"><img src="https://github.com/yarikroll/takeoff-educational-game/actions/workflows/ci.yml/badge.svg?branch=main" alt="Build and test status"></a>
  <img src="https://img.shields.io/github/languages/top/yarikroll/takeoff-educational-game" alt="Top language: C#">
  <a href="LICENSE"><img src="https://img.shields.io/github/license/yarikroll/takeoff-educational-game" alt="MIT License"></a>
</p>

## Navigation

[Play](#getting-started) · [Screenshots](#screenshots) · [Features](#features) · [How to play](#how-to-play) · [Install](#getting-started) · [Contributing](CONTRIBUTING.md)

## Gameplay preview

This is a desktop add-on for SimplePlanes; it does not run in a browser.

<p align="center">
  <img src="docs/images/gameplay.gif" alt="Gameplay recording placeholder" width="800">
</p>

## About

takeoff-educational game is an unofficial add-on for SimplePlanes. Choose an airspeed, launch down a runway, and use the debrief to understand what happened. Bring a design from the aircraft designer to check its wings, engines and takeoff performance. The add-on also includes interactive lessons, quizzes and cargo-delivery challenges.

> **What you'll learn**
>
> - How lift, weight, airspeed and stall speed relate.
> - How thrust, drag, wing shape and air density affect flight.
> - Why headwinds and tailwinds change the ground roll.
> - How cargo and flaps change a takeoff decision.

The estimates are simplified classroom models. They do not replace flying or testing the aircraft in SimplePlanes.

Read the [design critique](DESIGN.md) and [flight-model notes](MODEL.md) for more detail about the project's approach and assumptions.

## Features

- ✈️ Choose a liftoff speed and watch a runway roll play out.
- 🏅 Earn ratings in three trainer missions, then test your own design.
- 🧮 Check flight data and work through six aircraft calculations.
- 🎓 Take a randomized design quiz and browse short flight lessons.
- 📦 Deliver cargo across three changing airstrips in Airlift.
- 🔎 Review the result, replay the roll and read why it happened.

## Screenshots

Replace these placeholders with captures of the real game screens; capture notes are in [`docs/images/README.md`](docs/images/README.md).

<table>
  <tr>
    <td><img src="docs/images/screenshot-1.png" alt="Flight School menu screenshot placeholder"></td>
    <td><img src="docs/images/screenshot-2.png" alt="Flight Check screenshot placeholder"></td>
  </tr>
  <tr>
    <td><img src="docs/images/screenshot-3.png" alt="Runway challenge screenshot placeholder"></td>
    <td><img src="docs/images/screenshot-4.png" alt="Airlift screenshot placeholder"></td>
  </tr>
</table>

## How to play

Open **takeoff-educational game** from the SimplePlanes main menu and choose **Takeoff**. In the first three trainer missions, choose a liftoff speed at least 10% above stall speed and try to leave the runway before it ends. Cargo Run asks you to compare flaps-up and flaps-down takeoffs; Mountain Pass asks you to choose a headwind or tailwind. Your Plane tests the current aircraft on a 550 m runway. The rating rewards takeoff speeds close to the mission target.

In Airlift, choose a cargo load (each crate adds 60 kg), then try to deliver it on each of three airstrips. You get two attempts per stop; the better load counts. The game saves your best ratings and Airlift total locally. Other activities include Flight Check, Try the Math, Design Quiz and How It Works; each quiz round draws five questions from a bank of 18.

| Action | Control |
| --- | --- |
| Select a menu, lesson or answer | Click |
| Choose a liftoff speed or adjust a value | Drag the slider or use the on-screen controls |
| Reopen the panel in the designer or during flight | `F2` |
| Close the in-game panel | `Esc` |
| Fly the aircraft | Use the controls provided by SimplePlanes |

## Getting started

### Requirements

- A copy of SimplePlanes. The installer targets the Windows GOG Mono build; other game builds may use different interfaces.
- Windows PowerShell and write access to the game installation folder to install or uninstall the add-on.
- .NET SDK 8 to run the test suite. Building the plugin also requires the managed assemblies from the local SimplePlanes installation.

### Install the add-on

Close SimplePlanes, [download and extract the repository](https://github.com/yarikroll/takeoff-educational-game/archive/refs/heads/main.zip), then run PowerShell from the extracted folder:

```powershell
.\Install.ps1 -GameDir "C:\Games\SimplePlanes"
```

Replace the example path with the folder containing the game executable. The installer copies the plugin from `dist`, registers it in the game's Unity startup files and saves backups in `TakeoffBackup` under the game folder. Start SimplePlanes and choose **takeoff-educational game → Takeoff**.

While installed, the add-on hides the English **About** button in the main menu; uninstalling restores it. The original SimplePlanes credits remain in the base game.

To uninstall, close the game and run:

```powershell
.\Install.ps1 -GameDir "C:\Games\SimplePlanes" -Uninstall
```

### Test and build from source

Run the model tests from the repository root:

```sh
dotnet test tests/Takeoff.Tests.csproj --configuration Release
```

The tests do not require SimplePlanes. To build the Unity plugin, use a local game installation that includes the required managed assemblies, then copy the output DLL into `dist`:

```powershell
dotnet build src -c Release -p:GameDir="C:\Games\SimplePlanes"
Copy-Item src\bin\Release\netstandard2.1\Takeoff.FlightSchool.dll dist
```

The test command was run successfully in this environment using .NET runtime roll-forward because only .NET 11 was installed. The game and plugin build could not be run here: this environment is Linux and has no SimplePlanes installation.

## Tech stack and project structure

<details>
  <summary>Show stack and source layout</summary>

**Stack:** C# 9 plugin targeting .NET Standard 2.1, Unity 2022.3.62f3 game APIs, and NUnit tests targeting .NET 8. The plugin uses SimplePlanes ModTools interfaces and Unity UI. Its flight-model tests run independently of the game.

```text
.
├── .github/workflows/ci.yml   # Model test check
├── docs/images/               # README image placeholders and capture notes
├── dist/                      # Packaged plugin DLL
├── src/                       # Unity add-on and flight model
├── tests/                     # NUnit model and lesson tests
├── DESIGN.md                  # Design decisions and playtesting notes
├── Install.ps1                # Windows install and uninstall script
└── MODEL.md                   # Assumptions and equations
```

</details>

## Contributing

Bug reports, lesson improvements and code contributions are welcome. Read [`CONTRIBUTING.md`](CONTRIBUTING.md) for setup, test and pull request guidance. Please avoid including SimplePlanes game files or assets.

## License

This project is distributed under the [MIT License](LICENSE).

## Credits

Created by **Bekaidar and Iaroslav**. The project includes no third-party image or sound files; the small interface icons are drawn by the add-on at runtime, and the aircraft and game audio come from SimplePlanes. The flight lessons and model notes link to NASA Glenn educational material; see [`MODEL.md`](MODEL.md) for the referenced equations and sources. SimplePlanes is required separately, and its original credits remain in the base game.
