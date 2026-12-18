using System.Globalization;
using pract11_trpo_var9.Composite;
using pract11_trpo_var9.Services;

namespace pract11_trpo_var9.Models;

public sealed class CourseItemForm : ObservableObject
{
    private readonly CourseContext _context;
    private readonly ItemTypeOption[] _itemTypes;
    private ItemTypeOption _selectedType;
    private IReadOnlyList<ParentOption> _availableParents;
    private ParentOption? _selectedParent;
    private string _name;
    private string _durationText;

    public CourseItemForm(CourseContext context, ICourseItem? itemToEdit = null)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        ItemToEdit = itemToEdit;

        _itemTypes =
        [
            new ItemTypeOption(CourseItemType.Section, "Раздел"),
            new ItemTypeOption(CourseItemType.Material, "Учебный материал")
        ];
        _selectedType = itemToEdit is CourseMaterial ? _itemTypes[1] : _itemTypes[0];
        _name = itemToEdit?.Name ?? string.Empty;
        _durationText = itemToEdit is CourseMaterial material
            ? material.Duration.ToString(CultureInfo.InvariantCulture)
            : string.Empty;
        _availableParents = IsEditMode ? Array.Empty<ParentOption>() : BuildParents();
        _selectedParent = _availableParents.FirstOrDefault();
    }

    public ICourseItem? ItemToEdit { get; }

    public bool IsEditMode => ItemToEdit is not null;

    public bool IsAddMode => !IsEditMode;

    public IReadOnlyList<ItemTypeOption> ItemTypes => _itemTypes;

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value ?? string.Empty);
    }

    public string DurationText
    {
        get => _durationText;
        set => SetProperty(ref _durationText, value ?? string.Empty);
    }

    public ItemTypeOption SelectedType
    {
        get => _selectedType;
        set
        {
            if (value is null || IsEditMode || !SetProperty(ref _selectedType, value))
                return;

            OnPropertyChanged(nameof(IsMaterial));
            UpdateParents();
        }
    }

    public bool IsMaterial => _selectedType.Type == CourseItemType.Material;

    public IReadOnlyList<ParentOption> AvailableParents
    {
        get => _availableParents;
        private set => SetProperty(ref _availableParents, value);
    }

    public ParentOption? SelectedParent
    {
        get => _selectedParent;
        set => SetProperty(ref _selectedParent, value);
    }

    private void UpdateParents()
    {
        var previousSection = _selectedParent?.Section;
        AvailableParents = BuildParents();
        SelectedParent = AvailableParents.FirstOrDefault(option => ReferenceEquals(option.Section, previousSection))
                         ?? AvailableParents.FirstOrDefault();
    }

    private IReadOnlyList<ParentOption> BuildParents()
    {
        var options = new List<ParentOption>();

        if (!IsMaterial)
            options.Add(new ParentOption(_context.Course.Root, "Курс (корень)", true));

        foreach (var child in _context.Course.Root.Children.OfType<CourseSection>())
            AddSectionOptions(child, child.Name, options);

        return options;
    }

    private static void AddSectionOptions(CourseSection section, string path, List<ParentOption> options)
    {
        options.Add(new ParentOption(section, path, false));

        foreach (var child in section.Children.OfType<CourseSection>())
            AddSectionOptions(child, path + " / " + child.Name, options);
    }
}
