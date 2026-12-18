using pract11_trpo_var9.Composite;

namespace pract11_trpo_var9.Models;

public sealed class ItemTypeOption
{
    public ItemTypeOption(CourseItemType type, string title)
    {
        Type = type;
        Title = title;
    }

    public CourseItemType Type { get; }

    public string Title { get; }

    public override string ToString() => Title;
}
