using Pandora.src.Domain;
using Pandora.src.Exceptions;
using Pandora.src.Infrastructure.Storage;

namespace Pandora.src.Infrastructure.Persistence;

public class JsonMediaListRepository
{
    private readonly string path;

    public JsonMediaListRepository(
        string path)
    {
        this.path = path;
    }

    public async Task<MediaList> GetMediaList()
    {
        var list = await LocalDataStorage.LoadAsync<MediaList>(path)
            ?? throw new MediaListNotFoundException();

        return list;
    }

    public async Task AddMediaItem(MediaItem mediaItem)
    {
        var list = await LocalDataStorage.LoadAsync<MediaList>(path)
            ?? throw new MediaListNotFoundException();

        list.AddMediaItem(mediaItem);

        await LocalDataStorage.SaveAsync<MediaList>(path, list);
    }

    public async Task RemoveMediaItem(Guid id)
    {
        var list = await LocalDataStorage.LoadAsync<MediaList>(path)
            ?? throw new MediaListNotFoundException();

        list.RemoveMediaItem(id);

        await LocalDataStorage.SaveAsync<MediaList>(path, list);
    }

    public async Task UpdateMediaList(MediaList mediaList)
    {
        await LocalDataStorage.SaveAsync<MediaList>(path, mediaList);
    }
}
