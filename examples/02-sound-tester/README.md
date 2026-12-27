# A tester for songs and sound effects

Use this example to hear a change to a song, an instrument or an effect.

| Joystick 2 | What it does |
|---|---|
| left, right | chooses a song or an effect |
| fire | plays it |
| down | stops all sound |

An effect takes voice 3 from the music while it plays. A less important effect does not stop a more important one.

The kit's `sound` module plays the music from a raster interrupt. The example sets up this interrupt itself, in `start_interrupt()`.

## Build and run

You need `c64kit`, and `grousy` with the `joystick` module, which is newer than version 0.5.0.

1. In this folder, run `c64kit music music src`. This writes the songs, instruments and effects as Grousy modules.
2. Run `grousy grousy.json`.
3. Start `build/tester/tester.prg` in an emulator, for example `x64sc -autostart build/tester/tester.prg`.

For a 60 Hz C64, change `NTSC = false` to `NTSC = true` in `src/main.grousy`.

## Try this

- Change a number in `music/instruments.txt` or `music/effects.txt`. Do steps 1 to 3 again and listen.
- Add an effect to `music/effects.txt`. Then add its name and a line in `ENTRIES` to `src/main.grousy`.
