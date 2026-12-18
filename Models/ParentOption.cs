using pract11_trpo_var9.Composite;

namespace pract11_trpo_var9.Models;

public sealed class ParentOption
{
    public ParentOption(CourseSection section, string displayPath, bool isRoot)
    {
        Section = section;
        DisplayPath = displayPath;
        IsRoot = isRoot;
    }

    public CourseSection Section { get; }

    public string DisplayPath { get; }

    public bool IsRoot { get; }

    public override string ToString() => DisplayPath;
}
