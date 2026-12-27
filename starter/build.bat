@echo off
rem Builds the game: build\game\game.prg. The first error stops it.
rem It needs the programs c64kit and grousy in PATH, or their full names in the variables C64KIT and GROUSY.
setlocal
cd /d "%~dp0"
if not defined C64KIT set "C64KIT=c64kit"
if not defined GROUSY set "GROUSY=grousy"
"%C64KIT%" music music src || exit /b 1
"%GROUSY%" grousy.json || exit /b 1
