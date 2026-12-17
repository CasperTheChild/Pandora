namespace Pandora.src.Domain;

public class Category
{
    public CategoryId Id { get; private set; } = CategoryId.Generate();

    public string Name { get; private set; }

    public string Description { get; private set; }

    private List<MediaItemId> mediaItemIds = new List<MediaItemId>();

    public IReadOnlyCollection<MediaItemId> MediaItemIds => mediaItemIds;

    public Category(
        string name,
        string? description)
    {
        Name = name;
        Description = description ?? string.Empty;
    }

    // add
    // remove
}
