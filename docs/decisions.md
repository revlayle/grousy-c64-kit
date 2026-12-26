# Decisions

Each with its date and reason, newest last. Taken over on 2026-12-26 from Grousy's `docs/decisions.md`, which has the full entries of 2026-12-24 to 2026-12-26 ("The C64 game kit" and later).

## 2026-12-26: Taken over from Grousy

- **The kit is a repository of its own, with its own releases,** and names the Grousy version it needs. Reason: its parts would grow with each platform, and Grousy stays a language, a compiler and a basic library. The trade-off: a change in Grousy can break the kit without Grousy's tests showing it.
- **What exposes the machine or is a general technique goes in Grousy; what decides how a game is organised, or brings a file format of its own, goes here.**
- **Modules that the game calls, not a framework.** Reason: a person who builds a game with the kit must feel in control, and learns how a game works.
- **A game gets the modules by copying them into its project.** Reason: no new mechanism in Grousy, and a person can read and change them. The trade-off: a fix reaches a game only when it is copied again.
- **The sound engine of Emberline and Dawnline is kept as designed,** with its instrument, song and effect files (the developer likes how it works). What changes is in the roadmap, part A.
- **Converters are separate C# programs** that write `.grousy` modules or binary files. Reason: the compiler must not fill up with data formats, and a user need not have Python. No setting in `grousy.json` runs them; the starter has a script. The trade-off: a program builds with its old music, without a message, if the converter was not run.
- **PNG and text files before SpritePad and CharPad files. No level files:** a level's contents are each game's own.
- **Rows are generated as the screen scrolls, not kept as a map,** each from the seed and its number alone (`random.at`), so that they are the same in both directions.
- **Kit 1 is in two parts.** Reason: only the scroller needs the prototype, and the developer can start the cavern game after part A.

## 2026-12-26: Licenses

- **The tools are MIT; the modules, the starter, the examples and what the tools write are MIT No Attribution (MIT-0).** Reason: a game contains them, and must owe no notice. The same split as Grousy's.
