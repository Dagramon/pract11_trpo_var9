using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Navigation;
using pract11_trpo_var9.Composite;
using pract11_trpo_var9.Models;
using pract11_trpo_var9.Proxy;
using pract11_trpo_var9.Services;
using WpfValidation = System.Windows.Controls.Validation;

namespace pract11_trpo_var9.Pages;

public partial class AddItemPage : Page
{
    private readonly CourseContext _context;
    private readonly CourseItemForm _form;

    public AddItemPage(CourseContext context, ICourseItem? itemToEdit = null)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        InitializeComponent();
        _form = new CourseItemForm(context, itemToEdit);
        DataContext = _form;
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        if (!ValidateInputs())
            return;

        try
        {
            int? duration = null;

            if (_form.IsMaterial)
            {
                if (!int.TryParse(_form.DurationText.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsedDuration))
                    return;

                duration = parsedDuration;
            }

            if (_form.IsEditMode)
            {
                _context.Operations.UpdateItem(_form.ItemToEdit!, _form.Name, duration);
            }
            else
            {
                var parent = _form.SelectedParent!.Section;

                if (_form.IsMaterial)
                    _context.Operations.AddMaterial(parent, _form.Name, duration!.Value);
                else
                    _context.Operations.AddSection(parent, _form.Name);
            }

            NavigationService?.GoBack();
        }
        catch (ReadOnlyModeException ex)
        {
            MessageBox.Show(ex.Message, "Только просмотр", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        catch (CourseOperationException ex)
        {
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void BackButton_Click(object sender, RoutedEventArgs e)
    {
        NavigationService?.GoBack();
    }

    private bool ValidateInputs()
    {
        var invalidControls = new List<Control>();

        ValidateControl(NameTextBox, TextBox.TextProperty, invalidControls);

        if (_form.IsAddMode)
            ValidateControl(ParentComboBox, ComboBox.SelectedItemProperty, invalidControls);

        if (_form.IsMaterial)
            ValidateControl(DurationTextBox, TextBox.TextProperty, invalidControls);

        if (invalidControls.Count == 0)
            return true;

        invalidControls[0].Focus();

        var messages = invalidControls
            .SelectMany(WpfValidation.GetErrors)
            .Select(error => error.ErrorContent?.ToString())
            .Where(message => !string.IsNullOrWhiteSpace(message))
            .Distinct()
            .ToList();

        MessageBox.Show(
            messages.Count > 0
                ? string.Join(Environment.NewLine, messages)
                : "Неккоректные данные",
            "Ошибка ввода",
            MessageBoxButton.OK,
            MessageBoxImage.Warning);

        return false;
    }

    private static void ValidateControl(DependencyObject control, DependencyProperty property, List<Control> invalidControls)
    {
        var bindingExpression = BindingOperations.GetBindingExpression(control, property);
        bindingExpression?.UpdateSource();

        if (WpfValidation.GetHasError(control) && control is Control invalidControl)
            invalidControls.Add(invalidControl);
    }
}
