using System.Windows;
using pract11_trpo_var9.Services;
using pract11_trpo_var9.Pages;

namespace pract11_trpo_var9
{
    public partial class MainWindow : Window
    {
        private readonly CourseContext _context = new();

        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new CoursePage(_context));
        }
    }
}
