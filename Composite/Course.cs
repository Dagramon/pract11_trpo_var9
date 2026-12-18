namespace pract11_trpo_var9.Composite;

public sealed class Course
{
    public CourseSection Root { get; private set; } = new("Курс");

    public void ReplaceRoot(CourseSection root)
    {
        ArgumentNullException.ThrowIfNull(root);
        Root = root;
    }
}
