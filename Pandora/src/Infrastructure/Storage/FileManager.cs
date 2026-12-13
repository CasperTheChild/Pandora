using Pandora.src.Infrastructure.Persistence;
using System.IO;

namespace Pandora.src.Infrastructure.Storage;

public static class FileManager
{

    public static void CopyAudioFile(string sourcePath, string filename)
    {
        var destPath = Path.Combine(AppDataPath.AudioDirPath, filename);
        File.Copy(sourcePath, destPath);
    }

    // cant remove from other folders
    public static void RemoveFile(string path)
    {
        throw new NotImplementedException();
    }

    public static bool CheckFile(string path)
    {
        throw new NotImplementedException();
    }
}
