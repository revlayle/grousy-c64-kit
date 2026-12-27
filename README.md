# Grousy C64 kit

This repository helps you write a Commodore 64 game in [Grousy](https://github.com/revlayle/grousy), a small language that compiles to 6502 machine code. It has modules that you copy into your game, a project to start from, examples, and a tool that converts your files.

**The kit does not contain Grousy.** Grousy has its own repository. To build a game, you need the `grousy` program from a release, or one that you build from source.

The kit is at an early stage. It has a sound engine for music and sound effects, two examples and the starter project. A scroller, a status panel and more sprite examples come next. The plan is in [docs/roadmap.md](docs/roadmap.md).

## What you need

| Program | Where to get it |
|---|---|
| `grousy` | A [release](https://github.com/revlayle/grousy/releases) newer than 0.5.0, or a build of its `main` branch |
| `c64kit` | Build it from this repository, as below. There is no download yet |
| [.NET 10 SDK](https://dotnet.microsoft.com/download) | Necessary to build `c64kit`, or to build `grousy` from source |
| A C64 emulator, for example [VICE](https://vice-emu.sourceforge.io/) | To run the game |

**Grousy 0.5.0 is too old for the starter and the examples.** They use its `joystick` module, which is newer. If there is no newer release, build Grousy from source. [Getting started](https://github.com/revlayle/grousy/blob/main/docs/guide/01-getting-started.md) in its guide tells you how. The sound module and `c64kit` also work with 0.5.0.

## Start a game

1. In this repository, run `dotnet publish tools/C64Kit -c Release -o dist/c64kit`.
2. Add the folder `dist/c64kit` and the folder of `grousy` to your `PATH`.
3. Copy the `starter/` folder to a new place and give it the name of your game.
4. In the copy, run `build.bat` on Windows, or `./build.sh` on Linux and macOS.
5. Start `build/game/game.prg` in the emulator, for example `x64sc -autostart build/game/game.prg`.

The joystick in port 2 moves a ship, and fire plays a sound effect. The game is in `src/main.grousy`. The music and the effects are text files in `music/`.

The [user guide](docs/guide.md) goes on from here: how a frame works, how to write songs and sound effects, and what to do when something goes wrong.

## How it works

- You copy the kit's modules into your project. You can read them and change them.
- Your game has its own main loop, and it calls the modules. The kit does not call your game.
- You can use each module without the others, or write your own.
- The tools read files that you edit, for example songs. They write Grousy source or binary files. Then you build the game with `grousy`.

## What is here

| Folder | Contents |
|---|---|
| `modules/` | the Grousy modules that you copy into a game |
| `starter/` | a small project to copy and start from |
| `examples/` | short programs, each of which shows one more thing |
| `tools/` | `c64kit`, the program that converts your files |
| `docs/` | the [user guide](docs/guide.md), the plan, the decisions and the state of the work |

## License

The tools are under the [MIT license](LICENSE). The modules, the starter, the examples and the files that the tools write are under [MIT No Attribution](modules/LICENSE) (MIT-0). Thus your game has no license conditions from the kit.
