using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudoku
{
    class Cell
    {
        public int Row { get; set; }
        public int Column { get; set; }
        public int Value { get; set; }
        public bool IsChecked { get; set; }
    }
}
