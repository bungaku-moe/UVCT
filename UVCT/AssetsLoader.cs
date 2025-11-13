using AssetsTools.NET;
using AssetsTools.NET.Extra;
using Serilog;

namespace UVCT;

public class AssetsLoader
{
    private readonly AssetsManager _assetsManager = new();

    public List<VideoClipInfo> LoadAssetsFile(string filePath, string classdataPath = "")
    {
        ClassPackageFile? tpk = GetClassdata(classdataPath);
        if (tpk == null)
            Log.Error("Classdata database is not loaded. Assets file loading may fail.");

        AssetsFileInstance? assetsFileInstance = _assetsManager.LoadAssetsFile(filePath, true);
        AssetsFile? assetsFile = assetsFileInstance.file;
        _assetsManager.LoadClassDatabaseFromPackage(assetsFile.Metadata.UnityVersion);

        List<VideoClipInfo> videoClips = [];
        foreach (AssetFileInfo? videoClipInfo in assetsFile.GetAssetsOfType(AssetClassID.VideoClip))
        {
            AssetTypeValueField baseField = _assetsManager.GetBaseField(assetsFileInstance, videoClipInfo);
            string name = baseField["m_Name"].AsString;
            string? source = baseField["m_ExternalResources"]["m_Source"].AsString;
            ulong offset = baseField["m_ExternalResources"]["m_Offset"].AsULong;
            ulong size = baseField["m_ExternalResources"]["m_Size"].AsULong;
            
            videoClips.Add(new VideoClipInfo
            {
                Name = name,
                Source = source,
                Offset = offset,
                Size = size
            });

            Log.Information("VideoClip Name: {Name}", name);
            Log.Information("VideoClip Source: {Source}", source);
            Log.Information("VideoClip Offset: {Offset}", offset);
            Log.Information("VideoClip Size: {Size}", size);
        }
        
        return videoClips;
    }

    private ClassPackageFile? GetClassdata(string classdataPath = "")
    {
        if (string.IsNullOrEmpty(classdataPath))
        {
            classdataPath = Path.Combine(AppContext.BaseDirectory, "classdata.tpk");
            if (!File.Exists(classdataPath))
            {
                Log.Error($"classdata.tpk not found at the default location: {classdataPath}");
                Log.Information("You can specify a custom path by providing it as an argument to \'classdataPath\'.");
                return null;
            }
        }

        if (!File.Exists(classdataPath))
        {
            Log.Error($"classdata.tpk not found at: {classdataPath}");
            return null;
        }

        return _assetsManager.LoadClassPackage(classdataPath);
    }
}
