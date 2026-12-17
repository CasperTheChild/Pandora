using System.IO;

namespace Pandora.src.Infrastructure.Persistence;

public static class AppDataPath
{
    public static string Root { get; private set; }
        = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "Pandora",
            "Pandora");

    public static string DataPath =>
        Path.Combine(Root, "Data");

    public static string MediaDirPath =>
        Path.Combine(DataPath, "Media");

    public static string AudioDirPath =>
        Path.Combine(MediaDirPath, "Audio");

    public static string SettingsDirPath =>
        Path.Combine(DataPath, "Settings");



    // files
    public static string SettingsPath =>
        Path.Combine(SettingsDirPath, "settings.json");

    public static string MediaLibraryPath =>
        Path.Combine(DataPath, "medialibrary.json");

    public static string MediaItemsPath =>
        Path.Combine(DataPath, "mediaitems.json");
}
