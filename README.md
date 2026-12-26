# Grousy C64 kit

Modules and tools for a person who writes a Commodore 64 game in [Grousy](https://github.com/revlayle/grousy), a small language that compiles to 6502 machine code.

**There is nothing to use yet.** The plan is in [docs/roadmap.md](docs/roadmap.md). The first part is a sound engine for music and sound effects.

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
| `docs/` | the plan, the decisions and the state of the work |

## License

The tools are under the [MIT license](LICENSE). The modules, the starter, the examples and the files that the tools write are under [MIT No Attribution](modules/LICENSE) (MIT-0). Thus your game has no license conditions from the kit.
