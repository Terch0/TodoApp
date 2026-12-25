using System.Windows;
using TodoApp.Repositories;
using TodoApp.ViewModels;

namespace TodoApp.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            var repository = new TaskRepository("tasks.json");
            DataContext = new MainViewModel(repository);
        }
    }
}
