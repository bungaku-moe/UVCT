using Serilog;

namespace UVCT;

public class Transcoder
{
    private Logger _logger = new();
    private readonly AssetsLoader _assetsLoader = new();

    public void ExtractVideoClip(string assetFilePath, string? outputDirectory = "")
    {
        List<VideoClipInfo> videoClips = _assetsLoader.LoadAssetsFile(assetFilePath);
        string? assetFileDirectory = Path.GetDirectoryName(assetFilePath);
        
        foreach (VideoClipInfo videoClip in videoClips)
        {
            Log.Information("Extracting VideoClip: {Name}...", videoClip.Name);
    
            string source = Path.Combine(assetFileDirectory, videoClip.Source);
            ulong offset = videoClip.Offset;
            ulong size = videoClip.Size;
    
            if (size <= 0)
            {
                Log.Warning("VideoClip size is <= 0, skipping extraction.");
                continue;
            }

            if (string.IsNullOrEmpty(outputDirectory))
                outputDirectory = Path.Combine(assetFileDirectory, $"VideoClip_{Path.GetFileNameWithoutExtension(assetFilePath)}");
            
            Directory.CreateDirectory(outputDirectory);
            string outputPath = Path.Combine(outputDirectory, videoClip.Name);

            try
            {
                using FileStream input = new FileStream(source, FileMode.Open, FileAccess.Read, FileShare.Read);
                input.Seek((long)offset, SeekOrigin.Begin);

                using FileStream output = new FileStream(outputPath, FileMode.Create, FileAccess.Write);
                input.CopyTo(output, (int)Math.Min(size, 81920));
        
                Log.Information("Extracted to: {OutputPath}", videoClip.Name, outputPath);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to extract VideoClip: {Name}", videoClip.Name);
            }
        }
    }
}
