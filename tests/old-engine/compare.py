"""Compares c64kit and modules/sound.grousy with the engine they come from (docs/design.md, 3.8).

The old engine and its converter are read from the two games, ../c64-shmup and ../c64-run-and-gun, beside this
repository. Nothing is written there. Python 3 with Pillow, which the games' converter imports.

  python tests/old-engine/compare.py compare <game folder>...    every song and effect of a game, in both engines
  python tests/old-engine/compare.py record <game folder>        writes the recordings in tests/C64Kit.Tests/Reference

'compare' plays each song twice. First with files changed so that the known differences are gone: vibrato 1 and 3
become 2, 'arp 0 12 0' is removed, and c2^4 becomes c2. - every register must then be the same in every frame, but
the volume. Then with the files as they are, and it counts what differs. GROUSY is the grousy program.
"""
import glob
import importlib
import json
import os
import re
import shutil
import subprocess
import sys
from concurrent.futures import ThreadPoolExecutor

sys.dont_write_bytecode = True
ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
WORK = os.path.join(ROOT, "build", "old-engine")
REFERENCE = os.path.join(ROOT, "tests", "C64Kit.Tests", "Reference")
C64KIT = os.path.join(ROOT, "tools", "C64Kit", "bin", "Debug", "net10.0", "c64kit")
GROUSY = os.environ.get("GROUSY", "grousy")
BUFFER, CHUNK = 0x3000, 1600                # the recording in memory, and its frames in one run
REGISTERS = 25


def fresh(folder):
    shutil.rmtree(folder, ignore_errors=True)
    os.makedirs(folder)
    return folder


def convert(game, music, old, new):
    """Both converters, from the text files in 'music'."""
    sys.path.insert(0, os.path.join(game, "tools"))
    for m in ("conv", "music"):
        sys.modules.pop(m, None)
    converter = importlib.import_module("music")
    sys.path.pop(0)
    # The converter reads music/ beside the game's tools/; this reads another folder in its place.
    converter.rel = lambda path: os.path.join(os.path.dirname(music), path)

    def write(name, text):
        with open(os.path.join(old, name), "w", encoding="utf-8", newline="\n") as f:
            f.write(text)
    converter.convert(write)
    shutil.copy(os.path.join(game, "src", "sound.grousy"), old)
    subprocess.run([C64KIT, "music", music, new], check=True)
    shutil.copy(os.path.join(ROOT, "modules", "sound.grousy"), new)


PROGRAM = """
import sound
import effects
{imports}
const SID: ptr u8 = $D400
fn main() {{
    for i in 0..25 {{ SID[i] = 0 }}
    {start}
    var p: ptr u8 = {buffer}
    for t in 0..{frames} {{
        {events}
        sound.tick()
        if t >= {skip} {{
            for i in 0..25 {{ p[i] = SID[i] }}
            p += 25
        }}
    }}
}}
"""


def play(folder, name, song, effects, frames):
    """The registers after each frame. 'effects' is a list of (frame, name)."""
    recording = []
    for skip in range(0, frames, CHUNK):
        end = min(frames, skip + CHUNK)
        main = f"play_{name}_{skip}.grousy"
        events = "\n        ".join(f"if t == {t} {{ sound.play(effects.{e}) }}" for t, e in effects)
        with open(os.path.join(folder, main), "w", newline="\n") as f:
            f.write(PROGRAM.format(imports=f"import {song[0]}" if song else "", buffer=BUFFER, skip=skip, events=events,
                                   frames=f"({end} as u16)", start=f"sound.song(addr({song[0]}.{song[1]}))" if song else ""))
        size = (end - skip) * REGISTERS
        run = subprocess.run([GROUSY, "run", "--target", "c64", "--json", "--no-warnings", "--cycles", "2000000000",
                              "--dump", f"${BUFFER:X}:{size}", main], cwd=folder, capture_output=True, text=True)
        result = json.loads(run.stdout)
        if not result.get("returned"):
            raise SystemExit(f"{folder}/{main}: {run.stdout[:2000]}{run.stderr}")
        b = result["memory"][0]["bytes"]
        recording += [b[i:i + REGISTERS] for i in range(0, size, REGISTERS)]
    return recording


def streams(folder):
    """(module, song, voice): bytes, and (module, song): tempo."""
    found = {}
    for path in glob.glob(os.path.join(folder, "song_*.grousy")):
        text = open(path, encoding="utf-8").read()
        for m in re.finditer(r"private data _?(\w+)_v(\d): \[u8; _\] = \[([^\]]*)\]", text):
            found[os.path.basename(path)[:-7], m[1], int(m[2])] = [int(x) for x in m[3].split(",")]
        for m in re.finditer(r"^data (\w+): \[u8; 7\] = \[(\d+),", text, re.M):
            found[os.path.basename(path)[:-7], m[1], 0] = [int(m[2])]
    return found


def sixteenths(stream):
    total, length, i, back, times = 0, 4, 0, 0, 0
    while i < len(stream):
        b = stream[i]
        i += 1
        if b < 98:
            total += length
        elif b < 0xC0:
            length = (b & 63) + 1
        elif b == 0xE0:
            times, i = stream[i], i + 1
            back = i
        elif b == 0xE1:
            times -= 1
            if times:
                i = back
        elif b >= 0xFE:
            break
    return total


def without_known_differences(name, text):
    if name == "instruments.txt":
        text = re.sub(r"vib [13]", "vib 2", text)
        return re.sub(r"arp 0 \d+ 0\b", "", text)
    return re.sub(r"([a-g][+-]?)2\^4", r"\g<1>2.", text)


def report(what, old, new):
    """Counts the frames that differ, by kind of register. Volume is apart."""
    kinds = {0: "pitch", 1: "pitch", 2: "width", 3: "width", 4: "control", 5: "envelope", 6: "envelope"}
    count = {}
    for a, b in zip(old, new):
        for kind in {"volume" if r == 24 else "filter" if r > 20 else f"voice {r // 7 + 1} {kinds[r % 7]}"
                     for r in range(REGISTERS) if a[r] != b[r]}:
            count[kind] = count.get(kind, 0) + 1
    print(f"  {what}: {len(old)} frames; " + (", ".join(f"{k} {n}" for k, n in sorted(count.items())) or "the same"), flush=True)
    return {k for k in count if k != "volume"}


def compare(game):
    game = os.path.abspath(game)
    title = os.path.basename(game)
    failed = False
    for changed in (True, False):
        print(f"{title}, " + ("without the known differences" if changed else "files as they are"))
        base = fresh(os.path.join(WORK, title, "changed" if changed else "as_is"))
        music, old, new = (fresh(os.path.join(base, d)) for d in ("music", "old", "new"))
        for path in glob.glob(os.path.join(game, "music", "*.txt")):
            text, name = open(path, encoding="utf-8").read(), os.path.basename(path)
            with open(os.path.join(music, name), "w", encoding="utf-8", newline="\n") as f:
                f.write(without_known_differences(name, text) if changed else text)
        convert(game, music, old, new)
        a, b = streams(old), streams(new)
        if a.keys() != b.keys():
            raise SystemExit(f"different songs: {a.keys() ^ b.keys()}")
        for key in sorted(a):
            if a[key] != b[key]:
                print(f"  stream {key}: old {len(a[key])} bytes, new {len(b[key])}")
        text = open(os.path.join(new, "effects.grousy")).read()
        effects = [m[1] for m in re.finditer(r"^const (\w+) =", text, re.M) if m[1] != "COUNT"]
        jobs = []
        for module, song in sorted({k[:2] for k in a}):
            # Once through, into the loop's second pass, and longer for a short song.
            frames = max(sixteenths(a[module, song, v]) for v in (1, 2, 3)) * a[module, song, 0][0] + 600
            jobs.append((f"{module}.{song}", (module, song), [], frames))
        first = sorted(k[:2] for k in a)[0]
        plan = [(i * 100 + 30, e) for i, e in enumerate(effects)]
        for i in range(0, len(plan), 5):
            some = [(t - plan[i][0] + 30, e) for t, e in plan[i:i + 5]]
            names = " ".join(e for _, e in some)
            jobs.append((f"effects alone: {names}", None, some, 560))
            jobs.append((f"effects over {'.'.join(first)}: {names}", first, some, 560))

        def both(job):
            i, (_, song, fx, frames) = job
            return play(old, f"p{i}", song, fx, frames), play(new, f"p{i}", song, fx, frames)
        with ThreadPoolExecutor(8) as pool:
            for (what, *_), (x, y) in zip(jobs, pool.map(both, enumerate(jobs))):
                if report(what, x, y) and changed:
                    failed = True
    return failed


def record(game):
    game = os.path.abspath(game)
    base = fresh(os.path.join(WORK, "record"))
    old, new = (fresh(os.path.join(base, d)) for d in ("old", "new"))
    convert(game, os.path.join(REFERENCE, "music"), old, new)
    for name, song, effects, frames in RECORDINGS:
        last = [0] * REGISTERS
        with open(os.path.join(REFERENCE, f"{name}.txt"), "w", newline="\n") as f:
            f.write("; The old engine's SID registers after each frame: those that changed, register=value in hex.\n")
            for frame in play(old, name, song, effects, frames):
                f.write(" ".join(f"{r:02X}={v:02X}" for r, v in enumerate(frame) if v != last[r]) + "\n")
                last = frame


# The test ReferenceTests plays the same, and in "effects" also a SHOT at frame 80, which BOOM refuses: in the old engine
# BOOM would stand still for that frame, in the new one the SHOT changes nothing.
RECORDINGS = [
    ("clear", ("song_jingles", "clear"), [], 400),
    ("over", ("song_jingles", "over"), [], 500),
    ("notation", ("song_notation", "all"), [], 1500),
    ("effects", ("song_notation", "all"), [(20, "SHOT"), (60, "BONUS"), (75, "BOOM"), (130, "DIE"), (300, "SHOT")], 400),
]

if __name__ == "__main__":
    if sys.argv[1:2] == ["compare"] and sys.argv[2:]:
        sys.exit(any([compare(g) for g in sys.argv[2:]]))
    elif sys.argv[1:2] == ["record"] and len(sys.argv) == 3:
        record(sys.argv[2])
    else:
        sys.exit(__doc__)
