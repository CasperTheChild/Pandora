namespace Pandora.src.Exceptions;

public class MediaListNotFoundException
    : Exception
{
    public MediaListNotFoundException()
        : base("MediaList is not found!") { }
}
