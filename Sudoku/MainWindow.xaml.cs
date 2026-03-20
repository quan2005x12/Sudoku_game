using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace Sudoku
{
    public sealed partial class MainWindow : Window
    {
        public static string Difficulty;

        public MainWindow()
        {
            this.InitializeComponent();

            MainFrame.Navigate(typeof(MenuPage));
        }
    }
}