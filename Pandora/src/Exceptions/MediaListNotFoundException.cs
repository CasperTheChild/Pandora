namespace Pandora.src.Exceptions;

public class MediaListNotFoundException
    : Exception
{
    public MediaListNotFoundException(Guid id)
        : base($"MediaList {id} is not found!") { }

    public MediaListNotFoundException()
        : base($"MediaLists is not found!") { }
}
