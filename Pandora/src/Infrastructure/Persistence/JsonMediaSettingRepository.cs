using System.Configuration;

namespace Pandora.src.Infrastructure.Persistence;

public class JsonMediaSettingRepository
{
    private readonly string path;

    public JsonMediaSettingRepository(string path)
    {
        this.path = path;
    }

    public Configuration GetConfiguration(Guid mediaId)
    {
        throw new NotImplementedException();
    }

    public void UpdateConfiguration(Configuration configuration)
    {
        throw new NotImplementedException();
    }
}
