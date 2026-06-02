using Avalonia.Controls;
using ManagerSnippet.ViewModels;

namespace ManagerSnippet;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        
        DataContext = new MainWindowViewModel();
    }
}