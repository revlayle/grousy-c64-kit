# User guide

This guide takes you from an empty folder to a small C64 game with music and sound effects. It covers what the kit has now: the starter project, the `sound` module and the `c64kit` tool.

It does not teach the Grousy language. For that, see [Grousy's guide](https://github.com/revlayle/grousy/blob/main/docs/guide/README.md).

1. [Set up](#1-set-up)
2. [Your first game](#2-your-first-game)
3. [How a frame works](#3-how-a-frame-works)
4. [Sound in your game](#4-sound-in-your-game)
5. [Write music and effects](#5-write-music-and-effects)
6. [When a frame gets too long](#6-when-a-frame-gets-too-long)
7. [PAL and NTSC](#7-pal-and-ntsc)
8. [When something goes wrong](#8-when-something-goes-wrong)

## 1. Set up

You need three programs.

**`grousy`, the compiler.** It must have the `joystick` module, which is newer than version 0.5.0. Get a newer [release](https://github.com/revlayle/grousy/releases), or build the `main` branch from source. [Getting started](https://github.com/revlayle/grousy/blob/main/docs/guide/01-getting-started.md) in Grousy's guide tells you how to do both. To check a copy of Grousy, look for the file `platforms/c64/joystick.grousy` beside the program. A build of `main` can still give its version as 0.5.0.

**`c64kit`, the kit's tool.** Build it from this repository. You need the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```
dotnet publish tools/C64Kit -c Release -o dist/c64kit
```

**A C64 emulator.** This guide uses [VICE](https://vice-emu.sourceforge.io/), whose C64 program is `x64sc`.

Add the folders of `grousy` and `c64kit` to your `PATH`. If you do not want to change your `PATH`, set two variables to the full names of the programs. The build scripts read them:

| System | Commands |
|---|---|
| Windows, Command Prompt | `set GROUSY=C:\tools\grousy\grousy.exe` and `set C64KIT=C:\tools\c64kit\c64kit.exe` |
| Linux, macOS | `export GROUSY=~/tools/grousy/grousy` and `export C64KIT=~/tools/c64kit/c64kit` |

## 2. Your first game

1. Copy the folder `starter/` to a new place. Give the copy the name of your game.
2. In the copy, run `build.bat` on Windows, or `./build.sh` on Linux and macOS.
3. Run `x64sc -autostart build/game/game.prg`.

You see a ship and hear music. The joystick in port 2 moves the ship, and fire plays a sound. If you have no joystick, let VICE use the keyboard as joystick 2. The setting is in VICE's joystick settings.

The project has these files:

| File | Contents |
|---|---|
| `src/main.grousy` | your game |
| `src/sound.grousy` | the kit's sound module, a copy that belongs to you |
| `music/instruments.txt` | the instruments of the songs |
| `music/effects.txt` | the sound effects |
| `music/game.txt` | the song |
| `grousy.json` | what `grousy` builds |
| `build.bat`, `build.sh` | the two steps of a build |

A build has two steps. First, `c64kit music music src` reads the text files in `music/` and writes Grousy modules to `src/`. Then `grousy grousy.json` compiles the game. Do not edit `effects.grousy`, `instruments.grousy` or a `song_` file in `src/`. The next build writes them again.

**Change something.** In `src/main.grousy`, change `const SPEED = 2` to `const SPEED = 3`, and `c64.YELLOW` to `c64.CYAN`. Build and start the game again. The ship is faster, and it has a new color.

## 3. How a frame works

The C64 draws the picture 50 times in a second (60 on NTSC). Each time is a frame. A game does a small piece of work in each frame, and the pieces together look like movement.

The main loop in `src/main.grousy` is that piece of work, from top to bottom:

```
while true {
    wait_frame()
    sound.tick()
    joystick.read2()
    move_ship()
    show_ship()
    if joystick.two.pressed & joystick.FIRE != 0 { sound.play(effects.SHOT) }
}
```

| Line | What it does |
|---|---|
| `wait_frame()` | Waits until the C64 has drawn the last line of the picture. What you change now, nobody sees half done. |
| `sound.tick()` | Plays one frame of the music and the effects. |
| `joystick.read2()` | Reads joystick 2 once, for the whole frame. |
| `move_ship()` | Changes `x` and `y` by what is held down. |
| `show_ship()` | Gives `x` and `y` to the video chip. |
| the last line | Plays an effect in the frame in which you press fire. |

The kit never calls your game. You decide what occurs in a frame, and in what order.

`held` and `pressed` are different. `joystick.two.held` has a direction for as long as it is down, which is correct for movement. `joystick.two.pressed` has it only in the first frame, which is correct for a shot or a menu.

**Add something of your own.** This star falls down the screen behind the ship. Put these lines above `data HELP`:

```
const STAR = 46                                       // the screen code of a full stop
const STAR_TOP: ptr u8 = c64.SCREEN + 5 * 40 + 30     // row 5, column 30
var star: ptr u8 = STAR_TOP                           // where the star is on the screen
var star_wait: u8                                     // frames until it moves
```

Put this function at the end of the file:

```
/// Moves the star down the screen, one row in every 4 frames.
fn move_star() {
    if star_wait != 0 { star_wait -= 1; return }
    star_wait = 3
    star[0] = ' '
    star += 40                              // a row has 40 characters
    if star >= c64.SCREEN + 1000 { star = STAR_TOP }
    star[0] = STAR
}
```

Then call `move_star()` as the last line of the main loop.

Most parts of a game have this shape. Some variables say where a thing is, and a function moves it one step. The main loop calls the function once in each frame.

## 4. Sound in your game

The `sound` module plays music on the three voices of the SID, the C64's sound chip. A sound effect takes one of the voices while it plays.

| Call | What it does |
|---|---|
| `sound.song(addr(song_game.theme))` | Starts the song `theme` from the file `music/game.txt` |
| `sound.play(effects.SHOT)` | Starts the effect `SHOT` from `music/effects.txt` |
| `sound.stop()` | Stops all sound at once |
| `sound.tick()` | Plays one frame. Call it once in each frame, always from the same place |

Import each module that you name: `sound`, `effects`, and one `song_` module for each file of songs.

**Effects have an importance.** An effect replaces one that is less important or equally important. If a more important effect plays, `sound.play()` changes nothing. Thus a shot does not cut off an explosion.

**Effects take voice 3.** While an effect plays, you do not hear the music's notes on that voice. Put drums or a second melody there, not the main melody. To use a different voice, change the import: `import sound(EFFECT_VOICE = 1)`.

**What it costs.** With music, `tick()` takes about 1,000 to 1,300 of the 19,656 cycles in a PAL frame, and at most about 2,700. The code is about 1,350 bytes, plus your songs. If `music/` has no songs, or no effects, the code for them is not in your program. The comment at the top of `src/sound.grousy` has all the numbers.

**To add sound to a project that has none:**

1. Copy `modules/sound.grousy` from this repository to the folder of your source.
2. Make a folder `music/` with your text files.
3. Run `c64kit music music src` before `grousy`. If your source is not in `src`, give its folder instead.

## 5. Write music and effects

All the files in `music/` are plain text. A `;` starts a comment. Change a file, build, and listen.

To try sounds quickly, use `examples/02-sound-tester`. It plays each song and effect of its own `music/` folder when you choose it with the joystick.

### 5.1 A song, step by step

The starter's instruments are enough for this song. Make a file `music/tune.txt`:

```
song walk
tempo 7
v1 @lead o4 c4 e4 g4 e4
```

`song walk` names the song. `tempo 7` makes each sixteenth note 7 frames long, so a larger number is slower. `v1` is the first voice. `@lead` chooses an instrument and `o4` an octave. Then come four quarter notes.

To hear it, change two lines in `src/main.grousy`. The file `tune.txt` becomes the module `song_tune`:

- `import song_game` becomes `import song_tune`.
- `sound.song(addr(song_game.theme))` becomes `sound.song(addr(song_tune.walk))`.

**Make it repeat.** The song plays once and stops. Put a `:` where it must go on after its end:

```
v1 : @lead o4 c4 e4 g4 e4
```

**Make a melody.** `l8` gives each note without a number the length of an eighth. `>` goes one octave up and `<` one down. A `|` only shows you where a bar ends.

```
v1 : @lead o4 l8 e g >c <g e4 g4 | f a >c <a f4 a4 | g b >d <b g4 b4 | >c4 <g4 >c2
```

**Add a bass.** The bass plays the same figure on three notes. Give each figure a name, and use the name with a `$`. A pattern must be above the line that uses it.

```
bC = o2 c8 c8 >c8 <c8 c8 c8 >c8 <c8
bF = o2 f8 f8 >f8 <f8 f8 f8 >f8 <f8
bG = o2 g8 g8 >g8 <g8 g8 g8 >g8 <g8

v2 : @bass $bC | $bF | $bG | $bC
```

**Add drums.** `[ ]8` plays a part 8 times. The part can change its instrument between notes:

```
v3 : [@kick o2 c8 @hat o6 c8 @snare o4 c8 @hat o6 c8]8
```

This is the whole file:

```
; A short tune in C, four bars long.
song walk
tempo 7

bC = o2 c8 c8 >c8 <c8 c8 c8 >c8 <c8
bF = o2 f8 f8 >f8 <f8 f8 f8 >f8 <f8
bG = o2 g8 g8 >g8 <g8 g8 g8 >g8 <g8

v1 : @lead o4 l8 e g >c <g e4 g4 | f a >c <a f4 a4 | g b >d <b g4 b4 | >c4 <g4 >c2
v2 : @bass $bC | $bF | $bG | $bC
v3 : [@kick o2 c8 @hat o6 c8 @snare o4 c8 @hat o6 c8]8
```

All voices that repeat must be equally long. If they are not, `c64kit` tells you the length of each voice in bars.

### 5.2 The notation of songs

| Notation | Meaning |
|---|---|
| `song name` | starts a song. A file can have more than one |
| `tempo 7` | the frames in a sixteenth, 1 to 255. It is 6 if you do not give it |
| `v1` `v2` `v3` | adds to a voice. A voice can have more than one line |
| `name = ...` | gives a name to a pattern. `$name` puts the pattern in a voice |
| `c d e f g a b` | a note. `c+` is C sharp, `b-` is B flat |
| `r` | a rest |
| `c4` | the length: 1, 2, 4, 8 or 16. `c4.` is half as long again. 16 cannot have a dot |
| `l8` | the length of the notes that have no number. It is 4 at the start |
| `c2^8` | makes a note longer: here, a half and an eighth |
| `o4` `<` `>` | the octave, 0 to 7, then one down and one up. It is 4 at the start. `a4` in octave 4 is 440 Hz |
| `@lead` | the instrument of the notes that follow |
| `[ ... ]4` | plays a part 1 to 255 times. One part cannot be inside another |
| `:` | where the song goes on after its end. Without it, the voice stops |
| `\|` | nothing. It separates bars for the reader |

In a note, the number is always the length, not the octave: `c4` is a quarter note.

The file's name and the song's name become names in your program, so use letters, digits and `_`, and start with a letter. A Grousy keyword cannot be a name.

### 5.3 Instruments

`music/instruments.txt` has one instrument on each line, 32 at most:

```
; name    wave   options
lead      pulse  ad 09 sr 89 width 5 sweep 2 vib 2 short 2
kick      tri    ad 06 sr 00 slide -3 click
minor     pulse  ad 28 sr 48 width 3 arp 0 3 7 short 1
```

The wave is `tri` (soft), `saw` (bright), `pulse` (hollow to thin) or `noise` (for drums).

| Option | Range | Meaning |
|---|---|---|
| `ad` | two hex digits | attack and decay: how fast the note gets loud, then how fast it falls to its held volume |
| `sr` | two hex digits | sustain and release: the held volume, then how fast the note fades after its end |
| `width` | 0 to 15 | the shape of a `pulse` wave. 8 is square, and values far from 8 are thin |
| `sweep` | -128 to 127 | how much the width moves in each frame. It makes a `pulse` sound move |
| `vib` | 0 to 3 | vibrato. It starts at the note's 11th frame |
| `arp` | `0` and two numbers, 0 to 95 | a chord from one voice: the note, then notes this many semitones above it, in turn |
| `slide` | -128 to 127 | how much the pitch moves in each frame |
| `click` | none | the first frame is noise, for drums |
| `short` | 0 to 255 | stops the note this many frames early, so that notes are separate |

An option that you leave out is 0. For `ad` and `sr`, 0 is the fastest time or the lowest volume, and F is the slowest time or the highest volume.

To start, copy an instrument, give it a new name, and change one number at a time:

- **A drum or a pluck** has `sr 00`: it fades by itself. The second digit of `ad` is its length.
- **An organ** has `sr F0`: it stays loud until the note ends.
- **A slow, soft sound** has a high first digit in `ad`.
- **A minor chord** is `arp 0 3 7`, and a major chord is `arp 0 4 7`.

### 5.4 Sound effects

`music/effects.txt` has the effects. A name and its importance (1 to 255) start at the beginning of a line. The indented lines below it are its parts, which play in turn:

```
; wave  ad sr  pitch  slide in a frame  frames
SHOT 1
  pulse 06 00   80 -6  9
COIN 2
  pulse 05 00   70  0  4
  pulse 09 00  105  0 12
```

| Column | Range | Meaning |
|---|---|---|
| wave, `ad`, `sr` | as for instruments | the sound |
| pitch | 0 to 255 | the pitch at the start. A larger number is higher |
| slide | -128 to 127 | how much the pitch moves in each frame |
| frames | 1 to 255 | how long the part plays. 50 frames are a second |

A falling pitch sounds like a shot or a fall, and a rising one like a jump. `noise` with a low pitch and a slow decay is an explosion. Two short parts with different pitches are a signal, like `COIN`.

Each effect becomes a name in the module `effects`. After you add `COIN` to the file, `sound.play(effects.COIN)` plays it.

## 6. When a frame gets too long

The starter's main loop must do its work within one frame. If the work takes longer, the loop misses the next frame. The movement and the music then become slow.

**See how long the work takes.** Change the color of the border before the work, and change it back after:

```
wait_frame()
c64.vic.border = c64.RED
sound.tick()
```

At the end of the loop, add `c64.vic.border = c64.BLACK`. The height of the red band shows the time. When the band nears the full height of the screen, the frame is almost full.

**Move the music to an interrupt.** An interrupt stops the main program for a moment, does a small job, and lets the program go on. If `sound.tick()` is in an interrupt, the music keeps its speed when your game misses a frame.

`examples/02-sound-tester` works in this way. To change the starter:

1. Add this variable near the others:

   ```
   var frames: u8                      // counts the frames; the interrupt adds 1
   ```

2. Replace the function `wait_frame()` with these three functions:

   ```
   /// Runs once in each frame, at raster line 251, whatever the main program does at that time.
   interrupt fn frame() {
       c64.vic.irq_status = 1          // tells the VIC that its interrupt was seen
       sound.tick()
       frames += 1
   }

   /// Makes the VIC call frame() at line 251, the first one below the picture.
   fn start_interrupt() {
       c64.kernal_off()                // interrupts now go to our handler; they are held off until interrupts_on()
       c64.set_irq(addr(frame))
       c64.vic.control1 = c64.vic.control1 & $7F       // bit 8 of the line's number is 0
       c64.vic.raster = 251
       c64.vic.irq_status = 1          // forgets an interrupt from before
       c64.vic.irq_enable = 1
       c64.interrupts_on()
   }

   /// Waits until the interrupt has counted the next frame.
   fn wait_frame() {
       var now: u8 = frames
       while frames == now { }
   }
   ```

3. In `main()`, remove the line `c64.cia_irqs_off()`.
4. In `main()`, add `start_interrupt()` directly above `while true`.
5. In the main loop, remove `sound.tick()`. The interrupt calls it now, and it must not run twice.

After `c64.kernal_off()`, the C64's own routines are not available. Thus `c64.chrout(147)`, which clears the screen, must come before `start_interrupt()`.

## 7. PAL and NTSC

A European C64 (PAL) has about 50 frames in a second. An American one (NTSC) has about 60, and its sound chip runs a little faster. You choose the machine when you build:

```
import sound(NTSC = true)
```

With this, the music and the effects have the same speed as on PAL, and the notes have the correct pitch. The pitch of effects is about 4% higher.

This setting changes only the sound. Your game's own movement is still one step in each frame, so the ship is about 20% faster on NTSC. An NTSC frame is also shorter: 17,095 cycles, not 19,656.

To make a game for both machines, build two program files. To try the NTSC one, run `x64sc -ntsc -autostart build/game/game.prg`.

## 8. When something goes wrong

**`Cannot find module 'effects'`, or `'instruments'`, or a `song_` module.** `c64kit` did not run, or wrote to a different folder. Use the build script, or run `c64kit music music src` first. For a `song_` module, also check the name: `music/tune.txt` becomes `song_tune`.

**`Cannot find module 'joystick'`.** Your Grousy is too old. See [Set up](#1-set-up).

**You changed the music, but the game plays the old music.** Only `grousy` ran. It compiles the modules from the last time that `c64kit` ran, and gives no message. Use the build script.

**You removed a file of songs, but its module is still in `src/`.** `c64kit` deletes nothing. Delete the `song_` file yourself.

**An error from `c64kit`** gives the file, the line and the column, then what to do:

```
music\bad.txt:2:6: error: There is no instrument 'leed' in instruments.txt. Add it there, or correct the name
music\bad.txt:5:4: error: The voices' loops have different lengths: v1 0.5 bars, v2 0.25 bars. Make them the same
```

If there is an error, `c64kit` writes nothing, so the old modules stay as they were.

**There is no sound.** Check that `sound.tick()` runs once in each frame, and that the main loop does not stop. If you hear effects but no music, check that you call `sound.song()`.

**The music is too fast or too slow.** If it is too fast, `sound.tick()` probably runs twice in each frame, for example in the main loop and in an interrupt. If it is too slow, a frame's work takes too long. See [When a frame gets too long](#6-when-a-frame-gets-too-long).
