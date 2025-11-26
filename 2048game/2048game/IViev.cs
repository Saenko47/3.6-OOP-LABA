using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace _2048game
{
    internal interface IViev
    {
        void PrintField(Tile[,] Field, Grid grid, int Score);
       
    }
}
