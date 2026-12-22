# takeoff-educational-game

A SimplePlanes add-on by **Bekaidar and Iaroslav**.

Pick a liftoff speed, launch, and watch the runway disappear. Can you get airborne before you run out of pavement? Bring your own plane from the designer and see how wings and engines change the answer.

**[Download the add-on](https://github.com/yarikroll/takeoff-educational-game/archive/refs/heads/main.zip)** · [Design critique](DESIGN.md) · [Flight model](MODEL.md)

## Install

This unofficial add-on requires your own copy of SimplePlanes. Tested on the Windows GOG Mono build with Unity 2022.3.62f3. Other versions may have different interfaces.

1. Close SimplePlanes. Download and extract the ZIP.
2. Open PowerShell in the extracted folder containing `Install.ps1`. Replace the example path below with the folder containing your game executable.
3. Run the command, start SimplePlanes and choose **takeoff-educational-game → Takeoff**.

```powershell
.\Install.ps1 -GameDir "C:\Games\SimplePlanes"
```

The installer copies the plugin from `dist` and registers it in Unity's two JSON startup files. It backs up the previous files in `TakeoffBackup` inside the game folder. It needs write access to this folder. Run the same command to update. To uninstall, close the game and run the following command.

```powershell
.\Install.ps1 -GameDir "C:\Games\SimplePlanes" -Uninstall
```

## Three missions and a design trial

| Flight | Decision |
| --- | --- |
| First Solo | Leave enough speed above stall without wasting runway. |
| Cargo Run | Decide whether the extra lift from flaps is worth their drag. |
| Mountain Pass | Choose which way to take off in thin air on a short strip. |
| Your Plane | Try your own design on a 550 m runway. |

The first three missions use a trainer. Aim for three medals in each by lifting off close to the target. Best ratings are saved locally. **Why?** shows what happened. **Watch replay** repeats the prediction.

Choose **Check My Plane** to open the designer. Use the graduation cap or **F2** to reopen the panel after changes. **Flight Check** reads mass, wing geometry and engines. The speed slider tests level flight. **Takeoff** runs the design trial. Test actual handling separately with SimplePlanes' flight controls.

## Airlift

Choose **Airlift** to deliver supplies across three changing airstrips. Each crate weighs 60 kg. Watch the automatic liftoff speed change as you load the trainer. You get two tries per stop and keep the better delivery. Bank a win or risk a heavier load. The game saves your best total locally.

## Practice

**Design Quiz** draws five different questions from 18 and explains each answer. **Try the Math** uses your aircraft for six calculations, from weight to ground speed in a headwind. **How It Works** adds lessons on turns, cargo and runway wind alongside the NASA Glenn links.

While installed, the add-on hides the English About button in the main menu. Uninstalling restores it. The original SimplePlanes credits remain in the base game.

## Build from source

Use .NET SDK 8. Tests run without SimplePlanes. Building the plugin references the managed assemblies in your local installation.

```powershell
dotnet test tests -c Release
dotnet build src -c Release -p:GameDir="C:\Games\SimplePlanes"
Copy-Item src\bin\Release\netstandard2.1\Takeoff.FlightSchool.dll dist
```

The repository contains the add-on and its source. It excludes SimplePlanes executables, game libraries and assets. The predictions are for learning in the game only.
