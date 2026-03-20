using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudoku
{
    class Board
    {
        private Random rand = new Random();
        public Cell[,] board = new Cell[9, 9];

        public Board()
        {
            InitializeBoard();

        }
        public void InitializeBoard()
        {
            for (int row = 0; row < 9; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    board[row, col] = new Cell
                    {
                        Row = row,
                        Column = col,
                        Value = 0,
                        IsChecked = false
                    };
                }
            }
        }

        public void PrintBoard()
        {
            Console.WriteLine("Bàn cờ hiện tại. ");
            for (int row = 0; row < 9; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    Console.Write(board[row, col].Value + " ");
                }
                Console.WriteLine();
            }
        }
        public bool IsValidRow(int row, int num)
        {
            for (int col = 0; col < 9; col++)
            {
                if (board[row, col].Value == num)
                {
                    return false;
                }
            }
            return true;

        }

        public bool IsValidColumn(int col, int num)
        {
            for (int row = 0; row < 9; row++)
            {
                if (board[row, col].Value == num)
                {
                    return false;
                }

            }
            return true;
        }

        public bool IsValidBox(int row, int col, int num)
        {
            int startRow = row - (row % 3);
            int startCol = col - (col % 3);

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (board[startRow + i, startCol + j].Value == num)
                    {
                        return false;
                    }
                }
            }
            return true;


        }

        public bool IsValidMove(int row, int col, int num)
        {
            return IsValidBox(row, col, num) && IsValidColumn(col, num) && IsValidRow(row, num);
        }

        public bool FindEmptyCells(out int emptyRow, out int emptyCol)
        {
            for (int row = 0; row < 9; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    if (board[row, col].Value == 0)
                    {
                        emptyCol = col;
                        emptyRow = row;
                        return true;

                    }
                }
            }
            emptyRow = -1;
            emptyCol = -1;
            return false;
        }

        public bool Solve()
        {
            int row, col;
            if (!FindEmptyCells(out row, out col))
            {
                return true;
            }
            for (int num = 1; num <= 9; num++)
            {
                if (IsValidMove(row, col, num))
                {
                    board[row, col].Value = num;

                    if (Solve())
                    {
                        return true;
                    }
                    board[row, col].Value = 0;
                }
            }
            return false;
        }
        public bool FillBox(int rowStart, int colStart)
        {
            int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            int row, col;

            if (!FindEmptyCells(out row, out col))
            {
                return true;
            }

            for (int i = 0; i < numbers.Length; i++)
            {

                int numberIndex = rand.Next(0, numbers.Length);

                int temp = numbers[numberIndex];
                numbers[numberIndex] = numbers[i];
                numbers[i] = temp;

            }

            int index = 0;
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    board[rowStart + i, colStart + j].Value = numbers[index];
                    index++;
                }
            }
            return false;
        }

        public bool FillDiagonalBoxes()
        {
            for (int i = 0; i < 9; i += 3)
            {
                FillBox(i, i);
            }
            return false;
        }

        public bool Genarates()
        {

            FillDiagonalBoxes();
            if (Solve())
            {
                return true;
            }
            return true;
        }

        public void RemoveCells(int cellToRemove)
        {
            int row, col;
            int count = 0;
            while (count < cellToRemove)
            {
                row = rand.Next(0, 9);
                col = rand.Next(0, 9);

                if (board[row, col].Value != 0)
                {
                    board[row, col].Value = 0;
                    count++;
                }
            }
        }
        public void EasyLevel()
        {
            RemoveCells(30);
        }
        public void MediumLevel()
        {
            RemoveCells(40);
        }
        public void HardLevel()
        {
            RemoveCells(50);
        }
    }
}

