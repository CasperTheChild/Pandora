namespace Pandora.src.Domain;

public record CategoryId(Guid Value)
{
    public static CategoryId Generate()
        => new(Guid.NewGuid());

    public CategoryId(string value)
        : this(Guid.Parse(value))
    { }
}
