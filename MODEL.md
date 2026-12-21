# What takeoff-educational-game estimates

All calculations use SI units. The designer snapshot includes loaded mass, the game's wing area and span, and the installed engine modifiers. The snapshot refreshes on reopening the panel. The example trainer has a fixed thrust rating. Flaps and cargo in missions change only the lesson.

## Engine output

Conventional jet and legacy propeller ratings are converted from the game's scaled force and adjusted for the engine multiplier and direction. The model reduces available output in thinner air. It assumes full power, working fuel systems and adequate intakes. It does not simulate spool-up, damage, throttle programming or afterburner transitions.

Advanced propellers expose shaft power and diameter. For each propeller the model uses disk area A = πD²/4 and solves for the induced velocity u at axial airspeed V.

- Air power P = 2ρAu(V + u)²
- Thrust T = P / (V + u)

This avoids dividing by zero while parked. We use 80% of available shaft power as a classroom approximation for losses. Real efficiency changes with pitch, RPM and blade geometry. The estimates use the [NASA Glenn propeller introduction](https://www1.grc.nasa.gov/beginners-guide-to-aeronautics/propellers/) and [momentum model](https://www.grc.nasa.gov/WWW/k-12/VirtualAero/BottleRocket/airplane/propth.html). The assumption about losses belongs to this game.

The model sums forward contributions. A glider has zero engine thrust. Ducted and unrecognized engine configurations do not receive a powered flight verdict. This is a conventional fixed-wing model.

## Forces and runway

Dynamic pressure q = ρV²/2. Weight W = mg. Maximum lift is qS CLmax. Level flight requires CL = W/(qS). Stall speed is the square root of 2W/(ρS CLmax). Drag is qS times the sum of base drag and CL²/(π e AR), with aspect ratio AR = span²/S. The coefficients are editable assumptions.

See NASA Glenn's [lift equation](https://www1.grc.nasa.gov/beginners-guide-to-aeronautics/lift-equation/), [drag equation](https://www1.grc.nasa.gov/beginners-guide-to-aeronautics/drag-equation/) and [induced drag coefficient](https://www1.grc.nasa.gov/beginners-guide-to-aeronautics/induced-drag-coefficient/).

During the roll, acceleration equals net forward force divided by mass. Rolling resistance is 2.5% of the weight still on the wheels. The model advances ground speed and distance in steps no longer than 0.025 seconds. Wind changes the airspeed used for lift and drag. Replay time is compressed.

The mission target is 110% of modeled stall speed. It is a scoring rule for this game. After reaching the chosen airspeed, the model also checks for thrust beyond level-flight drag. A successful launch within 6% of the target earns three medals, within 15% earns two, and later successes earn one. The simulation excludes trim, stability, runway slope, ground effect, obstacles and the pilot's control inputs. Use the real game to check handling.
