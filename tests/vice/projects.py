"""Runs the examples and the starter in VICE, on a PAL and an NTSC C64, with a joystick that presses itself.

  python tests/vice/projects.py

Each project is copied to build/projects, with NTSC set for the machine, and built there. In front of its joystick.read2()
comes a routine that pulls the lines of CIA 1's port A low, as a joystick does. It checks from VICE's log that sound.tick()
runs once in each frame and how often the program calls sound.song(), play() and stop(), and from the screenshot where the
ship is. The screenshots, build/projects/<name>-<machine>/screen.png, are for a person to look at. Python 3 with Pillow.
GROUSY is the grousy program, VICE x64sc; c64kit is the debug build.
"""
import os
import re
import shutil
import subprocess
import sys
from concurrent.futures import ThreadPoolExecutor

from PIL import Image

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
C64KIT = os.path.join(ROOT, "tools", "C64Kit", "bin", "Debug", "net10.0", "c64kit")
GROUSY = os.environ.get("GROUSY", "grousy")
VICE = os.environ.get("VICE", "C:/Vice/bin/x64sc.exe")
MACHINES = {"pal": ("c64", 312 * 63), "ntsc": ("ntsc", 263 * 65)}
UP, DOWN, LEFT, RIGHT, FIRE = 1, 2, 4, 8, 16

# What the joystick does: (what is down, for how many frames). It is let go for 10 frames after each.
CORNER1 = [(RIGHT | DOWN | FIRE, 110), (FIRE, 5)]
CORNER2 = [(LEFT | UP, 110), (FIRE, 5), (FIRE, 5), (FIRE, 5)]
TESTER = [(FIRE, 60), (RIGHT, 5), (RIGHT, 5), (FIRE, 5), (LEFT, 5), (LEFT, 5), (LEFT, 5), (DOWN, 5)]

# Name, folder, joystick, the ship's place (left, top) in the picture, and the calls of song, play and stop.
RUNS = [
    ("sprite-right", "examples/01-joystick-sprite", CORNER1, (296, 178), None),
    ("sprite-left", "examples/01-joystick-sprite", CORNER2, (0, 0), None),
    ("tester", "examples/02-sound-tester", TESTER, None, (1, 1, 1)),
    ("starter-right", "starter", CORNER1, (296, 178), (1, 2, 0)),
    ("starter-left", "starter", CORNER2, (0, 0), (1, 3, 0)),
]

PRESS = """
data PRESSED: [u8; _] = [{pressed}]
data LASTS: [u8; _] = [{lasts}]
var press_step: u8
var press_time: u8

fn press() {{
    c64.cia1.port_a = $7F
    if press_step == len(LASTS) {{ return }}
    c64.cia1.port_a = $7F & ~PRESSED[press_step]
    press_time += 1
    if press_time == LASTS[press_step] {{ press_time = 0; press_step += 1 }}
}}
"""


def build(name, folder, joystick, machine):
    work = os.path.join(ROOT, "build", "projects", f"{name}-{machine}")
    shutil.rmtree(work, ignore_errors=True)
    shutil.copytree(os.path.join(ROOT, folder), work, ignore=shutil.ignore_patterns("build"))
    main = os.path.join(work, "src", "main.grousy")
    with open(main, encoding="utf-8") as f:
        text = f.read()
    steps = [(0, 10)] + [s for step in joystick for s in (step, (0, 10))]
    text = text.replace("        joystick.read2()\n", "        press()\n        joystick.read2()\n")
    text = text.replace("NTSC = false", f"NTSC = {str(machine == 'ntsc').lower()}")
    text += PRESS.format(pressed=", ".join(str(p) for p, _ in steps), lasts=", ".join(str(n) for _, n in steps))
    with open(main, "w", encoding="utf-8", newline="\n") as f:
        f.write(text)
    if os.path.exists(os.path.join(work, "music")):
        subprocess.run([C64KIT, "music", "music", "src"], cwd=work, check=True)
    run = subprocess.run([GROUSY, "grousy.json"], cwd=work, capture_output=True, text=True)
    if run.returncode:
        raise SystemExit(run.stdout + run.stderr)
    return work, re.search(r"Wrote (\S+)\.prg", run.stdout)[1], sum(n for _, n in steps)


def check(job):
    (name, folder, joystick, ship, calls), machine = job
    model, frame_cycles = MACHINES[machine]
    work, program, frames = build(name, folder, joystick, machine)
    program = os.path.join(work, program)
    log, shot, trace = (os.path.join(work, f) for f in ("calls.log", "screen.png", "trace.mon"))
    with open(program + ".vs", encoding="utf-8") as f:
        labels = {m[2]: m[1] for m in re.finditer(r"al C:(\w+) \.(\S+)", f.read())}
    names = [n for n in ("sound.tick", "sound.song", "sound.play", "sound.stop") if n in labels]
    with open(trace, "w") as f:
        f.write("".join(f"trace exec ${labels[n]}\n" for n in names))
    for _ in range(5):                      # VICE sometimes stops at its start; every run is the same
        for old in (log, shot):
            if os.path.exists(old):
                os.remove(old)
        subprocess.run([VICE, "-default", "-model", model, "-warp", "-sounddev", "dummy", "-monlog", "-monlogname", log,
                        "-moncommands", trace, "-autostartprgmode", "1", "-autostart", program + ".prg",
                        "-limitcycles", str(4_000_000 + (frames + 30) * frame_cycles), "-exitscreenshot", shot],
                       capture_output=True, cwd=work)
        if os.path.exists(shot):
            break
    else:
        return f"{name}, {machine}: VICE did not run to its end", False

    said = [f"{name}, {machine}:"]
    ok = True
    if calls:
        with open(log) as f:
            at = {n: [] for n in labels}
            for m in re.finditer(r"Trace +exec (\w+)\).*\n\.C:\w+ .*?(\d+)\s*\n", f.read()):
                for n in names:
                    if int(labels[n], 16) == int(m[1], 16):
                        at[n].append(int(m[2]))
        ticks = at["sound.tick"]
        gaps = [b - a for a, b in zip(ticks, ticks[1:])]
        found = tuple(len(at.get(n, [])) for n in ("sound.song", "sound.play", "sound.stop"))
        ok = len(ticks) >= frames and all(abs(g - frame_cycles) < 100 for g in gaps) and found == calls
        said.append(f"{len(ticks)} ticks, {min(gaps)} to {max(gaps)} cycles apart (a frame is {frame_cycles}); "
                    f"song, play, stop called {found}, expected {calls};")
    if ship:
        image = Image.open(shot).convert("RGB")
        yellow = [(x, y) for y in range(image.height) for x in range(image.width) if is_yellow(image.getpixel((x, y)))]
        # The picture is 320 x 200, 32 pixels from the left; its top is where VICE's screenshot of the machine begins it.
        left, top = min(x for x, _ in yellow) - 32, min(y for _, y in yellow) - (35 if machine == "pal" else 23)
        ok = ok and (left, top) == ship
        said.append(f"the ship is at {(left, top)}, expected {ship}")
    return " ".join(said), ok


def is_yellow(color):
    red, green, blue = color
    return red > 150 and green > 150 and blue < 150


def main():
    with ThreadPoolExecutor(5) as pool:
        results = list(pool.map(check, [(run, machine) for run in RUNS for machine in MACHINES]))
    for line, ok in results:
        print("ok    " if ok else "WRONG ", line)
    sys.exit(not all(ok for _, ok in results))


main()
