using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace Sudoku
{
    public sealed partial class MenuPage : Page
    {
        public MenuPage()
        {
            this.InitializeComponent();
        }

        private void Continue_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(GamePage));
        }

        private void NewGame_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(LevelPage));
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Exit();
        }
    }
}