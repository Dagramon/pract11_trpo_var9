using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using pract11_trpo_var9.Composite;
using pract11_trpo_var9.Models;
using pract11_trpo_var9.Proxy;
using pract11_trpo_var9.Services;

namespace pract11_trpo_var9.Pages;

public partial class CoursePage : Page
{
    private readonly CourseContext _context;

    public CoursePage(CourseContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        InitializeComponent();
    }

    private void CoursePage_Loaded(object sender, RoutedEventArgs e)
    {
        ReadOnlyCheckBox.IsChecked = _context.Operations.IsReadOnly;
        RefreshList();
    }

    private void RefreshList()
    {
        var entries = new List<CourseListEntry>();
        AddToList(_context.Course.Root, 0, entries);
        CourseList.ItemsSource = entries;
    }

    private static void AddToList(ICourseItem item, int depth, List<CourseListEntry> entries)
    {
        entries.Add(new CourseListEntry(item, depth));

        foreach (var child in item.Children)
            AddToList(child, depth + 1, entries);
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        NavigationService?.Navigate(new AddItemPage(_context));
    }

    private void EditButton_Click(object sender, RoutedEventArgs e)
    {
        if (CourseList.SelectedItem is not CourseListEntry entry)
        {
            MessageBox.Show("Выберите элемент для изменения", "Изменение", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        NavigationService?.Navigate(new AddItemPage(_context, entry.Item));
    }

    private void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (CourseList.SelectedItem is not CourseListEntry entry)
        {
            MessageBox.Show("Выберите элемент для удаления", "Удаление", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var item = entry.Item;

        if (ReferenceEquals(item, _context.Course.Root))
        {
            MessageBox.Show("Корневой элемент курса удалить нельзя", "Удаление", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        string suffix = item is CourseSection ? " со всеми вложенными элементами" : string.Empty;
        var confirmation = MessageBox.Show(
            $"Удалить элемент {item.Name}{suffix}?",
            "Подтверждение удаления",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (confirmation != MessageBoxResult.Yes)
            return;

        try
        {
            _context.Operations.RemoveItem(item);
            RefreshList();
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

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog
        {
            Title = "Сохранение курса",
            Filter = "JSON-файлы (*.json)|*.json|Все файлы (*.*)|*.*",
            FileName = "course.json",
            DefaultExt = ".json",
            AddExtension = true,
            OverwritePrompt = true
        };

        if (dialog.ShowDialog() != true)
            return;

        try
        {
            _context.Operations.SaveToJson(dialog.FileName);
            MessageBox.Show($"Файл сохранён", "Сохранение", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException or ArgumentException or JsonException)
        {
            MessageBox.Show($"Не удалось сохранить файл {ex.Message}", "Ошибка сохранения", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void LoadButton_Click(object sender, RoutedEventArgs e)
    {
        if (_context.Course.Root.Children.Count > 0)
        {
            var confirmation = MessageBox.Show(
                "Загрузить структуру курса из файла? ",
                "Загрузка",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (confirmation != MessageBoxResult.Yes)
                return;
        }

        var dialog = new OpenFileDialog
        {
            Title = "Загрузка курса",
            Filter = "JSON-файлы (*.json)|*.json|Все файлы (*.*)|*.*",
            DefaultExt = ".json",
            CheckFileExists = true,
            Multiselect = false
        };

        if (dialog.ShowDialog() != true)
            return;

        try
        {
            _context.Operations.LoadFromJson(dialog.FileName);
            RefreshList();
            MessageBox.Show($"Курс загружен", "Загрузка", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (ReadOnlyModeException ex)
        {
            MessageBox.Show(ex.Message, "Только просмотр", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        catch (CourseOperationException ex)
        {
            MessageBox.Show($"Не удалось загрузить курс {ex.Message}", "Ошибка загрузки", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException or ArgumentException or JsonException)
        {
            MessageBox.Show($"Не удалось загрузить файл {ex.Message}", "Ошибка загрузки", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void ReadOnlyCheckBox_Changed(object sender, RoutedEventArgs e)
    {
        _context.Operations.IsReadOnly = ReadOnlyCheckBox.IsChecked == true;
    }
}
