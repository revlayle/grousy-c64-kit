# A sprite that the joystick moves

The joystick in port 2 moves a ship. The ship stops at the edges of the picture.

This example uses no module of the kit. It shows a main loop that does its work once in each frame.

## Build and run

You need `grousy` with the `joystick` module, which is newer than version 0.5.0.

1. In this folder, run `grousy grousy.json`.
2. Start `build/sprite/sprite.prg` in an emulator, for example `x64sc -autostart build/sprite/sprite.prg`.

## Try this

- Change `SPEED` in `src/main.grousy`.
- Draw a different ship. Each `1` in `SHIP` is a pixel.
