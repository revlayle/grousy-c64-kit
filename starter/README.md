# My game

This folder is a small Commodore 64 game to start from. A ship moves with the joystick, music plays, and fire plays a sound effect. Change it into your own game. Then replace this text with a description of your game.

The folder comes from the [Grousy C64 kit](https://github.com/revlayle/grousy-c64-kit). The game is written in [Grousy](https://github.com/revlayle/grousy), a small language that compiles to 6502 machine code.

## What you need

This folder does not contain the programs that build the game.

| Program | Where to get it |
|---|---|
| `grousy`, the compiler | A [release](https://github.com/revlayle/grousy/releases) newer than 0.5.0, or [build it from source](https://github.com/revlayle/grousy/blob/main/docs/guide/01-getting-started.md) |
| `c64kit`, which converts the music | The [Grousy C64 kit](https://github.com/revlayle/grousy-c64-kit) |
| A C64 emulator, for example [VICE](https://vice-emu.sourceforge.io/) | To run the game |

Add the folders of `grousy` and `c64kit` to your `PATH`. As an alternative, set the variables `GROUSY` and `C64KIT` to the full names of the programs.

## Build and run

1. In this folder, run `build.bat` on Windows, or `./build.sh` on Linux and macOS.
2. Start `build/game/game.prg` in the emulator, for example `x64sc -autostart build/game/game.prg`.

The joystick in port 2 moves the ship.

For a 60 Hz C64, change `NTSC = false` to `NTSC = true` in `src/main.grousy`.

## What is here

| File or folder | Contents |
|---|---|
| `src/main.grousy` | the game |
| `src/sound.grousy` | the kit's sound module, a copy that belongs to you |
| `music/` | the instruments, the sound effects and the song, as text files |
| `grousy.json` | what `grousy` builds |
| `build.bat`, `build.sh` | the build: `c64kit` first, then `grousy` |
| `build/` | the finished game. The build makes this folder |
| `LICENSE` | the license of the kit's files, which has no conditions for your game |

The build also writes `instruments.grousy`, `effects.grousy` and the `song_` files in `src/`. Do not edit them, because the next build writes them again.

The kit's [user guide](https://github.com/revlayle/grousy-c64-kit/blob/main/docs/guide.md) tells you how a frame works and how to write songs and effects.
