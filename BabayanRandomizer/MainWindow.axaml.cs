using Avalonia.Controls;
using BabayanRandomizer.ViewModels;

namespace BabayanRandomizer
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}
