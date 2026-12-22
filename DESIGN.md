# Design critique

A calculator can answer whether an aircraft has enough lift, yet the player can finish without making a single decision. In takeoff-educational-game, players commit to a speed before the runway starts moving. The debrief links the outcome to a change they can test.

| Problem in the first version | Change in this build | How to evaluate it |
| --- | --- | --- |
| Asking beginners for thrust makes them guess the result of an engine calculation. | Read the installed engines. Recalculate thrust when speed or altitude changes. Call out unsupported propulsion. | Import a twin propeller design and compare thrust at two airspeeds. No manual engine input is required. |
| Opening several windows hides the aircraft and competes with the game's menus. | Use a native menu page, a compact designer panel and one primary action. Put equations behind an explicit choice. | A new player should see the plane and know how to begin without a keyboard shortcut. |
| A passive verdict has little replay value. | Let the player choose a speed, then introduce cargo, flaps and wind. | Try changing only one control after a missed takeoff. The outcome should be explainable. |
| Failure can feel arbitrary. | The replay shows speed and remaining distance. The debrief separates insufficient speed, insufficient power and runway overruns. **Why?** shows the actual margin. | A player should be able to predict which adjustment helps before the second launch. |
| A perfect trainer score says little about the player's plane. | Use the same force model on a design imported from the hangar. | Change a wing or engine, reopen the panel and try the same strip. |

## Replay and feedback

The original quiz let players skip every question and repeat the same six answers. Each round now samples five questions, rotates answer positions and locks the first choice before explaining the result.

Airlift asks how much the trainer can carry. The first delivery gives evidence for a second attempt. The best load counts so players can test a prediction without losing a successful delivery. Wind and altitude change the runway needed. Each strip is generated between two simulated roll distances to guarantee a feasible load.

## What still needs playtesting

The three training missions deliberately use repeatable conditions. Once a player knows the settings, memorization is possible. The design trial gives them a new situation, but it does not grade the actual 3D flight. The most useful next playtest is to ask a beginner to explain why the same speed works on one runway and fails on another before opening **Why?**.
