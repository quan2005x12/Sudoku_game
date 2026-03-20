using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using System;
using Windows.UI;

namespace Sudoku
{
    public sealed partial class GamePage : Page
    {
        Board? gameBoard;
        int[,] solution = new int[9, 9];
        TextBox[,] cells = new TextBox[9, 9]; // test push
        TextBox selectedCell;

        DispatcherTimer timer = new DispatcherTimer();
        int seconds = 0;
        int mistakes = 0;
        const int maxMistakes = 3;

        bool noteMode = false;

        int selectedNumber = 0;

        public GamePage()
        {
            this.InitializeComponent();
            

            txtLevel.Text = "Difficulty: " + MainWindow.Difficulty;
            txtTimer.Text = "Time: 00:00";
            txtMistake.Text = "Mistakes: 0/3";

            CreateBoard();
            NewGame();
            StartTimer();
        }

        void NewGame()
        {
            gameBoard = new Board();

            // tạo bảng hoàn chỉnh
            gameBoard.Genarates();

            // lưu đáp án
            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    solution[r, c] = gameBoard.board[r, c].Value;
                }
            }

            // chọn độ khó
            if (MainWindow.Difficulty == "Easy")
                gameBoard.EasyLevel();
            else if (MainWindow.Difficulty == "Medium")
                gameBoard.MediumLevel();
            else
                gameBoard.HardLevel();

            // hiển thị lên UI
            LoadBoardToUI();

            // reset
            mistakes = 0;
            txtMistake.Text = "Mistakes: 0/3";

            hintUsed = 0;
            seconds = 0;
            txtTimer.Text = "Time: 00:00";
            timer.Stop();
            timer.Start();

            selectedCell = null;      // ⭐ reset chọn ô
            selectedNumber = 0;       // ⭐ reset highlight số

            Highlight();              // ⭐ clear highlight
        }

        //Load dữ liệu lên UI
        void LoadBoardToUI()
        {
            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    int value = gameBoard.board[r, c].Value;

                    if (value != 0)
                    {
                        cells[r, c].Text = value.ToString();
                        cells[r, c].IsReadOnly = true;
                        cells[r, c].Foreground = new SolidColorBrush(Colors.Black);
                    }
                    else
                    {
                        cells[r, c].Text = "";
                        cells[r, c].IsReadOnly = false;
                    }
                }
            }
        }

    void Highlight(int row = -1, int col = -1)
        {
            int startRow = (row >= 0) ? (row / 3) * 3 : -1;
            int startCol = (col >= 0) ? (col / 3) * 3 : -1;


            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    // reset màu
                    cells[r, c].Background = new SolidColorBrush(Colors.White);
                    cells[r, c].FontWeight = Microsoft.UI.Text.FontWeights.Normal;

                    // highlight hàng + cột
                    if (row >= 0 && col >= 0)
                    {
                        if (r == row || c == col)
                            cells[r, c].Background = new SolidColorBrush(Colors.LightGray);

                        // 👉 highlight khối 3x3
                        if (r >= startRow && r < startRow + 3 && c >= startCol && c < startCol + 3)
                            cells[r, c].Background = new SolidColorBrush(Colors.LightGray);
                    }

                    // ⭐ cùng số
                    if (selectedNumber != 0 && cells[r, c].Text == selectedNumber.ToString())
                    {
                        cells[r, c].FontWeight = Microsoft.UI.Text.FontWeights.Bold;
                        cells[r, c].Background = new SolidColorBrush(Colors.LightYellow);
                    }
                }
            }

            // ô đang chọn (đậm hơn)
            if (row >= 0 && col >= 0)
            {
                cells[row, col].Background = new SolidColorBrush(Color.FromArgb(255, 180, 180, 180));
            }
        }

        void StartTimer()
        {
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        void Timer_Tick(object? sender, object? e)
        {
            seconds++;

            int min = seconds / 60;
            int sec = seconds % 60;

            txtTimer.Text = $"Time: {min:D2}:{sec:D2}";
        }

        void CreateBoard()
        {
            for (int i = 0; i < 9; i++)
            {
                SudokuGrid.RowDefinitions.Add(new RowDefinition());
                SudokuGrid.ColumnDefinitions.Add(new ColumnDefinition());
            }

            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    TextBox box = new TextBox();

                    box.FontSize = 24;
                    box.Foreground = new SolidColorBrush(Colors.Black);

                    box.TextAlignment = TextAlignment.Center;
                    box.VerticalContentAlignment = VerticalAlignment.Center;

                    box.BorderBrush = new SolidColorBrush(Colors.Gray);

                    Thickness border = new Thickness(1);

                    if (r % 3 == 0) border.Top = 3;
                    if (c % 3 == 0) border.Left = 3;

                    box.BorderThickness = border;

                    box.Background = new SolidColorBrush(Colors.White);
                    box.Margin = new Thickness(1);

                    int row = r;
                    int col = c;

                    box.GotFocus += (s, e) =>
                    {
                        selectedCell = box;

                        if (int.TryParse(box.Text, out int num))
                            selectedNumber = num;
                        else
                            selectedNumber = 0; // 👉 reset khi ô trống

                        int row = Grid.GetRow(box);
                        int col = Grid.GetColumn(box);

                        Highlight(row, col);
                    };

                    Grid.SetRow(box, r);
                    Grid.SetColumn(box, c);

                    SudokuGrid.Children.Add(box);
                    cells[r, c] = box;
                }
            }
        }

        private void Note_Click(object sender, RoutedEventArgs e) // chưa code logic ghi chú, tạm để bật tắt chế độ ghi chú
        {
            noteMode = !noteMode;

            // đổi màu nút để biết đang bật/tắt
            Button btn = sender as Button;
            if (noteMode)
            {
                btn.Content = "Note: ON"; // ⭐ đổi chữ
                btn.Background = new SolidColorBrush(Colors.LightBlue);
            }
            else
            {
                btn.Content = "Note: OFF"; // ⭐ đổi chữ
                btn.Background = new SolidColorBrush(Colors.Blue);
            }
        }

        // Hint
        int hintUsed = 0;
        const int maxHint = 3;

        private async void Hint_Click(object sender, RoutedEventArgs e)
        {
            if (selectedCell == null || selectedCell.IsReadOnly) return;

            btnHint.Content = $"Hint ({maxHint - hintUsed})";

            // ❗ Nếu đã hết lượt hint
            if (hintUsed >= maxHint)
            {
                ContentDialog dialog = new ContentDialog();
                dialog.Title = "No more hints";
                dialog.Content = "You have used all available hints.";
                dialog.CloseButtonText = "OK";
                dialog.XamlRoot = this.XamlRoot;

                await dialog.ShowAsync();
                return;
            }

            int row = Grid.GetRow(selectedCell);
            int col = Grid.GetColumn(selectedCell);

            selectedCell.Text = solution[row, col].ToString();
            selectedCell.Foreground = new SolidColorBrush(Colors.Green);
            
            hintUsed++;
        }

        private void Erase_Click(object sender, RoutedEventArgs e)
        {
            if (selectedCell != null && !selectedCell.IsReadOnly)
            {
                selectedCell.Text = "";
                selectedNumber = 0; // ⭐ reset số

                int row = Grid.GetRow(selectedCell);
                int col = Grid.GetColumn(selectedCell);

                Highlight(row, col); // ⭐ update lại UI
            }
        }

        private async void Number_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            int number = int.Parse(btn.Content.ToString());

            // 👉 luôn lưu số để highlight
            selectedNumber = number;

            // 👉 nếu đã chọn ô → highlight full
            if (selectedCell != null)
            {
                int row = Grid.GetRow(selectedCell);
                int col = Grid.GetColumn(selectedCell);
                Highlight(row, col);
            }
            else
            {
                // 👉 chưa chọn ô vẫn highlight số
                Highlight();
            }

            // 👉 nếu chưa chọn ô thì không nhập số
            if (selectedCell == null || selectedCell.IsReadOnly) return;

            int rowCell = Grid.GetRow(selectedCell);
            int colCell = Grid.GetColumn(selectedCell);

            if (noteMode)
            {
                if (selectedCell == null || selectedCell.IsReadOnly) return;

                // lấy note cũ từ Tag
                string notes = selectedCell.Tag as string ?? "";

                string numStr = number.ToString();

                // toggle note
                if (notes.Contains(numStr))
                {
                    notes = notes.Replace(numStr, "");
                }
                else
                {
                    notes += numStr;
                }

                // lưu lại
                selectedCell.Tag = notes;

                // hiển thị dạng nhiều số
                selectedCell.Text = string.Join(" ", notes.ToCharArray());

                selectedCell.FontSize = 15;
                selectedCell.Foreground = new SolidColorBrush(Colors.Blue);

                // 👉 Căn góc trên bên trái
                selectedCell.TextAlignment = TextAlignment.Left;
                selectedCell.VerticalContentAlignment = VerticalAlignment.Top;

                // 👉 đảm bảo sát góc
                selectedCell.Padding = new Thickness(1, 1, 0, 0);
                return;
            }

            // reset note trước khi nhập số chính
            selectedCell.Tag = null; // ❗ xoá note

            if (solution[rowCell, colCell] == number)
            {
                selectedCell.Text = number.ToString();
                selectedCell.Foreground = new SolidColorBrush(Colors.Purple);
                ResetCellFormatting(selectedCell);
            }
            else
            {
                selectedCell.Text = number.ToString();
                selectedCell.Foreground = new SolidColorBrush(Colors.Red);
                ResetCellFormatting(selectedCell);

                mistakes++;
                txtMistake.Text = "Mistakes: " + mistakes + "/3";

                if (mistakes >= maxMistakes)
                {
                    timer.Stop();

                    ContentDialog dialog = new ContentDialog();
                    dialog.Title = "Game Over";
                    dialog.Content = "You made 3 mistakes!";
                    dialog.PrimaryButtonText = "New Game";
                    dialog.SecondaryButtonText = "Exit";
                    dialog.XamlRoot = this.XamlRoot;

                    var result = await dialog.ShowAsync();

                    if (result == ContentDialogResult.Primary)
                    {
                        // quay về chọn level
                        Frame.Navigate(typeof(LevelPage));
                    }
                    else if (result == ContentDialogResult.Secondary)
                    {
                        NewGame(); // reset luôn game tại chỗ
                    }
                }
            }

            // kiểm tra thắng
            if (CheckWin())
            {
                timer.Stop();

                ContentDialog dialog = new ContentDialog();
                dialog.Title = "You Win!";
                dialog.Content = "Congratulations! You solved the Sudoku.";
                dialog.CloseButtonText = "Back to Menu";
                dialog.XamlRoot = this.XamlRoot;

                dialog.ShowAsync();
            }

        }

        bool CheckWin()
        {
            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    if (string.IsNullOrEmpty(cells[r, c].Text))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        // Hàm bổ trợ để reset định dạng ô
        private void ResetCellFormatting(TextBox box)
        {
            box.FontSize = 24;
            box.TextAlignment = TextAlignment.Center;
            box.VerticalContentAlignment = VerticalAlignment.Center;
            box.Padding = new Thickness(3);
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(MenuPage));
        }

        private void NewGame_Click(object sender, RoutedEventArgs e)
        {
            NewGame();

            mistakes = 0;
            txtMistake.Text = "Mistakes: 0/3";

            hintUsed = 0;
            seconds = 0;
            txtTimer.Text = "Time: 00:00";
            timer.Stop();
            timer.Start();

            selectedCell = null;      // ⭐ reset chọn ô
            selectedNumber = 0;       // ⭐ reset highlight số

            Highlight();              // ⭐ clear highlight
        }

    }
}