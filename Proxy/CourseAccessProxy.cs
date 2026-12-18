using pract11_trpo_var9.Composite;

namespace pract11_trpo_var9.Proxy;

public sealed class CourseAccessProxy : ICourseOperations
{
    private readonly ICourseOperations _inner;

    public CourseAccessProxy(ICourseOperations inner)
    {
        _inner = inner ?? throw new ArgumentNullException(nameof(inner));
    }

    public bool IsReadOnly { get; set; }

    public CourseSection AddSection(CourseSection parent, string name)
    {
        EnsureWritable();
        return _inner.AddSection(parent, name);
    }

    public CourseMaterial AddMaterial(CourseSection parent, string name, int durationMinutes)
    {
        EnsureWritable();
        return _inner.AddMaterial(parent, name, durationMinutes);
    }

    public void UpdateItem(ICourseItem item, string name, int? durationMinutes)
    {
        EnsureWritable();
        _inner.UpdateItem(item, name, durationMinutes);
    }

    public void RemoveItem(ICourseItem item)
    {
        EnsureWritable();
        _inner.RemoveItem(item);
    }

    public void SaveToJson(string filePath)
    {
        _inner.SaveToJson(filePath);
    }

    public void LoadFromJson(string filePath)
    {
        EnsureWritable();
        _inner.LoadFromJson(filePath);
    }

    private void EnsureWritable()
    {
        if (IsReadOnly)
        {
            throw new ReadOnlyModeException(
                "Включён режим Только просмотр: изменение структуры курса запрещено");
        }
    }
}
