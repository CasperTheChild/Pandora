using Pandora.src.Domain;
using Pandora.src.Infrastructure;
using Pandora.src.Infrastructure.Persistence;
using Pandora.src.Infrastructure.Storage;
using System.IO;
using System.Threading.Tasks;

namespace Pandora.src.Application;

public class MediaManager
{
    private readonly string originPath;
    private readonly string dataPath;

    private readonly MediaOrchestrator _audioPlayer;
    private readonly JsonMediaListRepository _mediaListRepository;
    private readonly JsonMediaSettingRepository _mediaSettingRepository;

    public MediaManager()
    {
        originPath = System.Reflection.Assembly.GetExecutingAssembly().Location
            ?? throw new ArgumentNullException(nameof(originPath));

        dataPath = $"{originPath}";

        _audioPlayer = new();
        _mediaListRepository = new(dataPath);
    }

    public async Task<MediaList> GetMediaList()
    {
        return await _mediaListRepository.GetMediaList();
    }

    public async Task AddMediaItem(MediaItem item)
    {
        await _mediaListRepository.AddMediaItem(item);
    }

    public async Task RemoveMediaItem(MediaItem item)
    {
        await _mediaListRepository.RemoveMediaItem(item.Id.Value);
    }

    public async Task UpdateMediaItem(MediaList list)
    {
        await _mediaListRepository.UpdateMediaList(list);
    }
}
