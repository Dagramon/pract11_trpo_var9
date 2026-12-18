namespace pract11_trpo_var9.Composite;

public interface ICourseItem
{
    string Name { get; set; }

    int Duration { get; }

    bool IsSection { get; }

    IReadOnlyList<ICourseItem> Children { get; }
}
