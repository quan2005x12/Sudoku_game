using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Sudoku
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class LevelPage : Page
    {
        public LevelPage()
        {
            this.InitializeComponent();
        }

        private void Easy_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.Difficulty = "Easy";
            Frame.Navigate(typeof(GamePage));
        }

        private void Medium_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.Difficulty = "Medium";
            Frame.Navigate(typeof(GamePage));
        }

        private void Hard_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.Difficulty = "Hard";
            Frame.Navigate(typeof(GamePage));
        }
    }
}
