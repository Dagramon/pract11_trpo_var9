using pract11_trpo_var9.Composite;

namespace pract11_trpo_var9.Proxy;

public interface ICourseOperations
{
    CourseSection AddSection(CourseSection parent, string name);

    CourseMaterial AddMaterial(CourseSection parent, string name, int durationMinutes);

    void UpdateItem(ICourseItem item, string name, int? durationMinutes);

    void RemoveItem(ICourseItem item);

    void SaveToJson(string filePath);

    void LoadFromJson(string filePath);
}
