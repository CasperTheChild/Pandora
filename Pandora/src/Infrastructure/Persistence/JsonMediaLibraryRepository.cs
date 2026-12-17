using Pandora.src.Domain;
using Pandora.src.Exceptions;
using Pandora.src.Infrastructure.Storage;
using System.IO;

namespace Pandora.src.Infrastructure.Persistence;

public class JsonMediaLibraryRepository
{
    private readonly string path = AppDataPath.MediaLibraryPath;
    private readonly LocalDataStorage storage = new();

    public JsonMediaLibraryRepository()
    {
    }

    public async Task<MediaLibrary> GetMediaListAsync()
    {
        var list = await storage.LoadAsync<MediaLibrary>(path)
            ?? new([]);

        return list;
    }

    public async Task UpdateMediaListAsync(MediaLibrary mediaList)
    {
        await storage.SaveAsync<MediaLibrary>(path, mediaList);
    }
}
