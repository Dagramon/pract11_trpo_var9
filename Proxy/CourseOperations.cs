using pract11_trpo_var9.Composite;
using pract11_trpo_var9.Services;

namespace pract11_trpo_var9.Proxy;

public sealed class CourseOperations : ICourseOperations
{
    private readonly Course _course;
    private readonly CourseJsonStorage _storage;

    public CourseOperations(Course course, CourseJsonStorage storage)
    {
        _course = course ?? throw new ArgumentNullException(nameof(course));
        _storage = storage ?? throw new ArgumentNullException(nameof(storage));
    }

    public CourseSection AddSection(CourseSection parent, string name)
    {
        if (parent is null)
            throw new CourseOperationException("Не выбран родительский раздел");

        if (!_course.Root.ContainsItem(parent))
            throw new CourseOperationException("Родительский раздел не принадлежит курсу");

        string cleanedName = ValidateName(name);
        var section = new CourseSection(cleanedName);
        parent.Add(section);
        return section;
    }

    public CourseMaterial AddMaterial(CourseSection parent, string name, int durationMinutes)
    {
        if (parent is null)
            throw new CourseOperationException("Не выбран родительский раздел");

        if (ReferenceEquals(parent, _course.Root))
            throw new CourseOperationException("Учебный материал можно добавить только в раздел или подраздел");

        if (!_course.Root.ContainsItem(parent))
            throw new CourseOperationException("Родительский раздел не принадлежит курсу");

        string cleanedName = ValidateName(name);

        if (durationMinutes is < 1 or > 100000)
            throw new CourseOperationException("Продолжительность должна быть целым числом от 1 до 100000 минут");

        var material = new CourseMaterial(cleanedName, durationMinutes);
        parent.Add(material);
        return material;
    }

    public void UpdateItem(ICourseItem item, string name, int? durationMinutes)
    {
        if (item is null)
            throw new CourseOperationException("Не выбран элемент для изменения");

        if (!_course.Root.ContainsItem(item))
            throw new CourseOperationException("Элемент не найден в структуре курса");

        string cleanedName = ValidateName(name);

        switch (item)
        {
            case CourseMaterial material:
                if (durationMinutes is null)
                    throw new CourseOperationException("Укажите продолжительность материала");

                if (durationMinutes is < 1 or > 100000)
                    throw new CourseOperationException("Продолжительность должна быть целым числом от 1 до 100000 минут");

                material.Name = cleanedName;
                material.Duration = durationMinutes.Value;
                break;

            case CourseSection section:
                section.Name = cleanedName;
                break;

            default:
                throw new CourseOperationException("Неизвестный тип элемента курса");
        }
    }

    public void RemoveItem(ICourseItem item)
    {
        if (item is null)
            throw new CourseOperationException("Не выбран элемент для удаления");

        if (ReferenceEquals(item, _course.Root))
            throw new CourseOperationException("Корневой элемент курса удалить нельзя");

        var parent = _course.Root.FindParentSection(item);
        if (parent is null)
            throw new CourseOperationException("Элемент не найден в структуре курса");

        parent.Remove(item);
    }

    public void SaveToJson(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new CourseOperationException("Не указан путь для сохранения");

        _storage.Save(_course, filePath);
    }

    public void LoadFromJson(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new CourseOperationException("Не указан путь для загрузки");

        var root = _storage.Load(filePath);
        _course.ReplaceRoot(root);
    }

    private static string ValidateName(string name)
    {
        string cleanedName = (name ?? string.Empty).Trim();

        if (cleanedName.Length == 0)
            throw new CourseOperationException("Введите название элемента");

        if (cleanedName.Length > 100)
            throw new CourseOperationException("Название не должно превышать 100 символов");

        return cleanedName;
    }
}
