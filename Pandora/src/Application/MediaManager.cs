using Pandora.src.Domain;
using Pandora.src.Infrastructure;
using Pandora.src.Infrastructure.Persistence;
using Pandora.src.Infrastructure.Storage;
using System.IO;
using System.Threading.Tasks;

namespace Pandora.src.Application;

public class MediaManager
{
    private MediaLibrary? mediaLibrary;

    private readonly string originPath;
    private readonly string dataPath;

    private readonly MediaOrchestrator _audioPlayer;
    private readonly JsonMediaLibraryRepository _mediaLibraryRepository;
    //private readonly JsonMediaSettingRepository _mediaSettingRepository;

    private MediaManager()
    {
        originPath = System.Reflection.Assembly.GetExecutingAssembly().Location
            ?? throw new ArgumentNullException(nameof(originPath));

        dataPath = $"{originPath}";

        _audioPlayer = new();
        _mediaLibraryRepository = new();
    }

    public async static Task<MediaManager> CreateAsync()
    {
        var mediaManager = new MediaManager();

        await mediaManager.InitializeAsync();

        return mediaManager;
    }

    public async Task InitializeAsync()
    {
        mediaLibrary = await _mediaLibraryRepository.GetMediaListAsync();
    }

    public MediaLibrary? GetMediaLibrary()
    {
        return mediaLibrary;
    }

    public async Task AddMediaItem(MediaItem item)
    {
        if (mediaLibrary is null)
            return;

        mediaLibrary.AddMediaItem(item);

        await _mediaLibraryRepository.UpdateMediaListAsync(mediaLibrary);
    }

    public async Task RemoveMediaItem(MediaItem item)
    {
        if (mediaLibrary is null)
            return;

        mediaLibrary.RemoveMediaItem(item.Id.Value);

        await _mediaLibraryRepository.UpdateMediaListAsync(mediaLibrary);
    }
}
