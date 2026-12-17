namespace Pandora.src.Domain;

public class MediaLibrary
{
    private IList<MediaItem> mediaItems = new List<MediaItem>();

    public IReadOnlyCollection<MediaItem> MediaItems => mediaItems.AsReadOnly();

    public MediaLibrary(
        IList<MediaItem> mediaItems)
    {
        this.mediaItems = mediaItems;
    }

    public static MediaLibrary Create()
    {
        return new MediaLibrary(
            []);
    }

    //public void Enable()
    //    => IsEnabled = true;

    //public void Disable()
    //    => IsEnabled = false;

    public void AddMediaItem(MediaItem item)
    {
        if (mediaItems.Contains(item))
            throw new ArgumentException("This list already contains this item");

        mediaItems.Add(item);
    }

    public void RemoveMediaItem(Guid id)
    {
        var mediaItem = mediaItems
            .FirstOrDefault(c => c.Id.Value == id);

        if (mediaItem is null)
            throw new ArgumentNullException(nameof(mediaItem));

        mediaItems.Remove(mediaItem);
    }

    //private void ValidateName(string name)
    //{
    //    if (string.IsNullOrWhiteSpace(name))
    //        throw new ArgumentNullException(nameof(name));

    //    if (name.Length < 5 || name.Length > 100)
    //        throw new ArgumentOutOfRangeException(
    //            nameof(name),
    //            "Name length should be between 5 and 100");
    //}
}
