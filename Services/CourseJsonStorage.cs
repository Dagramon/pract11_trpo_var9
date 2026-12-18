using System.IO;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using pract11_trpo_var9.Composite;
using pract11_trpo_var9.Proxy;

namespace pract11_trpo_var9.Services;

public sealed class CourseJsonStorage
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public void Save(Course course, string filePath)
    {
        ArgumentNullException.ThrowIfNull(course);

        var dto = ToDto(course.Root);
        string json = JsonSerializer.Serialize(dto, SerializerOptions);
        File.WriteAllText(filePath, json, new UTF8Encoding(false));
    }

    public CourseSection Load(string filePath)
    {
        string json = File.ReadAllText(filePath);

        CourseItemDto? dto;
        try
        {
            dto = JsonSerializer.Deserialize<CourseItemDto>(json, SerializerOptions);
        }
        catch (JsonException ex)
        {
            throw new CourseOperationException($"Некорректный JSON-файл: {ex.Message}");
        }

        if (dto is null)
            throw new CourseOperationException("Файл не содержит структуры курса");

        if (!IsType(dto, "section"))
            throw new CourseOperationException("Корневой элемент курса должен быть разделом");

        return BuildSection(dto);
    }

    private static CourseItemDto ToDto(ICourseItem item)
    {
        if (item is CourseSection section)
        {
            return new CourseItemDto
            {
                Type = "section",
                Name = section.Name,
                Children = section.Children.Select(ToDto).ToList()
            };
        }

        if (item is CourseMaterial material)
        {
            return new CourseItemDto
            {
                Type = "material",
                Name = material.Name,
                DurationMinutes = material.Duration
            };
        }

        throw new CourseOperationException("Неизвестный тип элемента курса");
    }

    private static CourseSection BuildSection(CourseItemDto dto)
    {
        string name = ValidateName(dto.Name);
        var section = new CourseSection(name);

        if (dto.Children is null)
            return section;

        foreach (var child in dto.Children)
        {
            if (child is null)
                throw new CourseOperationException("Структура курса содержит пустой элемент");

            if (IsType(child, "section"))
            {
                section.Add(BuildSection(child));
            }
            else if (IsType(child, "material"))
            {
                section.Add(BuildMaterial(child));
            }
            else
            {
                throw new CourseOperationException(
                    $"Неизвестный тип элемента курса");
            }
        }

        return section;
    }

    private static CourseMaterial BuildMaterial(CourseItemDto dto)
    {
        string name = ValidateName(dto.Name);

        if (dto.DurationMinutes is null)
            throw new CourseOperationException($"Не указана продолжительность материала {name}");

        int duration = dto.DurationMinutes.Value;
        if (duration is < 1 or > 100000)
            throw new CourseOperationException(
                $"Продолжительность материала {name} должна быть числом от 1 до 100000 минут");

        return new CourseMaterial(name, duration);
    }

    private static string ValidateName(string? name)
    {
        string cleanedName = (name ?? string.Empty).Trim();

        if (cleanedName.Length == 0)
            throw new CourseOperationException("Название элемента курса не может быть пустым");

        if (cleanedName.Length > 100)
            throw new CourseOperationException("Название элемента курса не должно превышать 100 символов");

        return cleanedName;
    }

    private static bool IsType(CourseItemDto dto, string expectedType)
    {
        return string.Equals(dto.Type, expectedType, StringComparison.OrdinalIgnoreCase);
    }

    private sealed class CourseItemDto
    {
        [JsonPropertyName("type")]
        public string Type { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("durationMinutes")]
        public int? DurationMinutes { get; set; }

        [JsonPropertyName("children")]
        public List<CourseItemDto>? Children { get; set; }
    }
}
