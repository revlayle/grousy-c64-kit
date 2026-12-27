#!/bin/sh
# Builds the game: build/game/game.prg. The first error stops it.
# It needs the programs c64kit and grousy in PATH, or their full names in the variables C64KIT and GROUSY.
set -e
cd "$(dirname "$0")"
"${C64KIT:-c64kit}" music music src
"${GROUSY:-grousy}" grousy.json
