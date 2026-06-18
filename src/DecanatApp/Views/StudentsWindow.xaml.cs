using System.Windows;
using DecanatApp.ViewModels;

namespace DecanatApp.Views;

public partial class StudentsWindow : Window
{
    public StudentsWindow()
    {
        InitializeComponent();
        StudentVM studentVM = new StudentVM();
        DataContext = studentVM;
        
    }
}