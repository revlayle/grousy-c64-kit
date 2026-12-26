using C64Kit.Sid;

if (args is ["music", var musicFolder, var outputFolder])
{
    try
    {
        return MusicCommand.Run(musicFolder, outputFolder, Console.Error);
    }
    catch (Exception e) when (e is IOException or UnauthorizedAccessException)
    {
        Console.Error.WriteLine($"c64kit: error: {e.Message}");
        return 1;
    }
}

Console.Error.WriteLine("""
    c64kit converts the files of a C64 game to modules for Grousy.

    Usage:
      c64kit music <music folder> <output folder>

    music   reads instruments.txt, effects.txt and the songs (every other .txt file) in the
            music folder, and writes instruments.grousy, effects.grousy and song_<file>.grousy
            to the output folder, the one that has the game's sound.grousy
    """);
return 1;
