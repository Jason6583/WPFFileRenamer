using System.Windows;
using WPFFileRenamer.ViewModels;

namespace WPFFileRenamer
{
    public partial class MainWindow : Window
    {
        private MainViewModel mainViewModel;
        public MainWindow()
        {
            InitializeComponent();
            this.mainViewModel = new MainViewModel();
            this.DataContext = mainViewModel;

        }
    }
}