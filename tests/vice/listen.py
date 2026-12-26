"""Plays a song and all effects in VICE, on a PAL and an NTSC C64, and checks what reaches the SID.

  python tests/vice/listen.py [<music folder> <song>]       <song> is module.name: song_front.title
  python tests/vice/listen.py --hear pal|ntsc [...]         opens VICE with sound, for a person to listen

Without a song it plays a reference song of the tests. VICE's monitor logs each store to the SID, with its cycle.
The registers after each frame must be those that the grousy program's emulator gives. A screenshot is in
build/listen/<machine>/screen.png. GROUSY is the grousy program, VICE x64sc.
"""
import json
import os
import re
import shutil
import subprocess
import sys
from concurrent.futures import ThreadPoolExecutor

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
C64KIT = os.path.join(ROOT, "tools", "C64Kit", "bin", "Debug", "net10.0", "c64kit")
GROUSY = os.environ.get("GROUSY", "grousy")
VICE = os.environ.get("VICE", "C:/Vice/bin/x64sc.exe")
MACHINES = {"pal": ("c64", 312 * 63), "ntsc": ("ntsc", 263 * 65)}
SONG_FRAMES, EFFECT_FRAMES, BUFFER, CHUNK = 200, 60, 0x3000, 1600       # as in listen.grousy

EXPECTED = """
import sound(NTSC = {ntsc})
import effects
import play
const SID: ptr u8 = $D400
fn main() {{
    for i in 0..25 {{ SID[i] = 0 }}
    play.start()
    var p: ptr u8 = {buffer}
    var next: u16 = {song}
    var n: u8 = 1
    for t in 0..{end} {{
        if t == next {{ sound.play(n); n += 1; next += {effect} }}
        sound.tick()
        if t >= {start} {{
            for i in 0..25 {{ p[i] = SID[i] }}
            p += 25
        }}
    }}
}}
"""


def grousy(folder, *arguments):
    run = subprocess.run([GROUSY, *arguments], cwd=folder, capture_output=True, text=True)
    if run.returncode:
        sys.exit(run.stdout + run.stderr)
    return run.stdout


def build(machine, music, song):
    folder = os.path.join(ROOT, "build", "listen", machine)
    shutil.rmtree(folder, ignore_errors=True)
    os.makedirs(folder)
    subprocess.run([C64KIT, "music", music, folder], check=True)
    shutil.copy(os.path.join(ROOT, "modules", "sound.grousy"), folder)
    ntsc = str(machine == "ntsc").lower()
    program = open(os.path.join(ROOT, "tests", "vice", "listen.grousy")).read().replace("NTSC = false", f"NTSC = {ntsc}")
    with open(os.path.join(folder, "listen.grousy"), "w") as f:
        f.write(program)
    with open(os.path.join(folder, "play.grousy"), "w") as f:
        f.write(f"import sound\nimport {song.split('.')[0]}\nfn start() {{ sound.song(addr({song})) }}\n")
    grousy(folder, "--target", "c64", "listen.grousy")
    return folder


def expected(folder, ntsc, frames):
    recording = []
    for start in range(0, frames, CHUNK):
        end = min(frames, start + CHUNK)
        with open(os.path.join(folder, "expected.grousy"), "w") as f:
            f.write(EXPECTED.format(ntsc=ntsc, buffer=BUFFER, song=SONG_FRAMES, effect=EFFECT_FRAMES, start=start, end=f"({end} as u16)"))
        out = json.loads(grousy(folder, "run", "--target", "c64", "--json", "--no-warnings", "--cycles", "500000000",
                                "--dump", f"${BUFFER:X}:{(end - start) * 25}", "expected.grousy"))
        b = out["memory"][0]["bytes"]
        recording += [b[i:i + 25] for i in range(0, len(b), 25)]
    return recording


def check(machine, music, song):
    folder = build(machine, music, song)
    model, frame_cycles = MACHINES[machine]
    count = int(re.search(r"const COUNT = (\d+)", open(os.path.join(folder, "effects.grousy")).read())[1])
    frames = SONG_FRAMES + EFFECT_FRAMES * count
    log, shot, trace = (os.path.join(folder, f) for f in ("sid.log", "screen.png", "trace.mon"))
    with open(trace, "w") as f:
        f.write("trace store $d400 $d418\ntrace store $d020\n")      # the border's push the last of the SID's out of a buffer
    for _ in range(5):                      # VICE sometimes stops at its start or its end; every run is the same
        for old in (log, shot):
            if os.path.exists(old):
                os.remove(old)
        subprocess.run([VICE, "-default", "-model", model, "-warp", "-sounddev", "dummy", "-monlog", "-monlogname", log,
                        "-moncommands", trace, "-autostartprgmode", "1", "-autostart", os.path.join(folder, "listen.prg"),
                        "-limitcycles", str(4_000_000 + (frames + 90) * frame_cycles), "-exitscreenshot", shot], capture_output=True)
        if os.path.exists(shot):
            break
    else:
        return f"{machine}: VICE did not run to its end", False

    # "#1 (Trace store d404) ..." and then ".C:0be9  9D 00 D4  STA $D400,X  - A:41 X:0B Y:03 SP:ea ..-..I..  3141764"
    stores = []
    for m in re.finditer(r"Trace store (d4\w\w)\).*\n\.C:(\w+) .*?ST([AXY]) .*?A:(\w+) X:(\w+) Y:(\w+) .*?(\d+)\s*\n", open(log).read()):
        if int(m[2], 16) < 0xA000:          # not the KERNAL's own, when the machine starts
            stores.append((int(m[7]), int(m[1], 16) - 0xD400, int(m["AXY".index(m[3]) + 4], 16)))
    want = expected(folder, str(machine == "ntsc").lower(), frames)
    begin, registers, at, spans = stores[0][0], [0] * 25, 0, []
    for t in range(frames - 1):             # stop() comes straight after the last frame's tick
        first = at
        while at < len(stores) and round((stores[at][0] - begin) / frame_cycles) == t:
            registers[stores[at][1]] = stores[at][2]
            at += 1
        if at > first:
            spans.append(stores[at - 1][0] - stores[first][0])
        if registers != want[t]:
            return f"{machine}: frame {t} differs: VICE {bytes(registers).hex()}, expected {bytes(want[t]).hex()}", False
    for _, register, value in stores[at:]:
        registers[register] = value
    if any(registers):
        return f"{machine}: not silent after stop()", False
    return f"{machine}: {frames} frames and {count} effects as expected, {len(stores)} stores, at most {max(spans)} cycles from a frame's first to its last", True


def main(arguments):
    hear = arguments[1] if arguments[:1] == ["--hear"] else None
    rest = arguments[2:] if hear else arguments
    music, song = rest if rest else (os.path.join(ROOT, "tests", "C64Kit.Tests", "Reference", "music"), "song_notation.all")
    if hear:
        folder = build(hear, music, song)
        subprocess.Popen([VICE, "-default", "-model", MACHINES[hear][0], "-autostart", os.path.join(folder, "listen.prg")])
        return
    with ThreadPoolExecutor() as pool:
        results = list(pool.map(lambda m: check(m, music, song), MACHINES))
    for line, _ in results:
        print(line)
    sys.exit(not all(ok for _, ok in results))


main(sys.argv[1:])
