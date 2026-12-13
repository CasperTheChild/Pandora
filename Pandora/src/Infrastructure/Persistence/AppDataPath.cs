using System.IO;

namespace Pandora.src.Infrastructure.Persistence;

public class AppDataPath
{
    public string Root { get; private set; }

    public string DataPath =>
        Path.Combine(Root, "Data");

    public string TestPath =>
        Path.Combine(Root, "Data", "testModel.json");

    public AppDataPath()
    {
        Root = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "Pandora");
    }
}
