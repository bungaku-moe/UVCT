using UVCT;
using System;

namespace UVCT.Konsole;

public static class Program
{
    private static void Main(string[] args)
    {
        AssetsLoader assetsLoader = new();
        assetsLoader.LoadAssetsFile(args[0]);

        Transcoder transcoder = new();
        transcoder.ExtractVideoClip(args[0]);
    }
}
