namespace pract11_trpo_var9.Composite;

public sealed class CourseSection : ICourseItem
{
    private readonly List<ICourseItem> _children = new();

    public CourseSection(string name)
    {
        Name = name;
    }

    public string Name { get; set; }

    public int Duration => _children.Sum(child => child.Duration);

    public bool IsSection => true;

    public IReadOnlyList<ICourseItem> Children => _children;

    public void Add(ICourseItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        _children.Add(item);
    }

    public bool Remove(ICourseItem item)
    {
        return _children.Remove(item);
    }

    public CourseSection? FindParentSection(ICourseItem target)
    {
        foreach (var child in _children)
        {
            if (ReferenceEquals(child, target))
                return this;

            if (child is CourseSection childSection)
            {
                var parent = childSection.FindParentSection(target);
                if (parent is not null)
                    return parent;
            }
        }

        return null;
    }

    public bool ContainsItem(ICourseItem target)
    {
        if (ReferenceEquals(this, target))
            return true;

        foreach (var child in _children)
        {
            if (ReferenceEquals(child, target))
                return true;

            if (child is CourseSection childSection && childSection.ContainsItem(target))
                return true;
        }

        return false;
    }
}
