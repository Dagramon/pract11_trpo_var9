using System.Windows;
using pract11_trpo_var9.Composite;

namespace pract11_trpo_var9.Models;

public sealed class CourseListEntry
{
    public CourseListEntry(ICourseItem item, int depth)
    {
        Item = item;
        Depth = depth;
    }

    public ICourseItem Item { get; }

    public int Depth { get; }

    public string Name => Item.Name;

    public int Duration => Item.Duration;

    public Thickness Indent => new(Depth * 20, 0, 0, 0);
}
