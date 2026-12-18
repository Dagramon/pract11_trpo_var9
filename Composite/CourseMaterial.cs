namespace pract11_trpo_var9.Composite;

public sealed class CourseMaterial : ICourseItem
{
    public CourseMaterial(string name, int duration)
    {
        Name = name;
        Duration = duration;
    }

    public string Name { get; set; }

    public int Duration { get; set; }

    public bool IsSection => false;

    public IReadOnlyList<ICourseItem> Children => Array.Empty<ICourseItem>();
}
