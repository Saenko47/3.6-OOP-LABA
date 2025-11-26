using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace _2048game
{
    internal class GameViev
    {
        private readonly Grid grid;
        private readonly IViev gridPrinter;

            
       
        public GameViev(Grid grid, IViev gridPrinter)
        {
            this.grid = grid;
            this.gridPrinter = gridPrinter;
           
        }
        
        public void PrintField(Tile?[,] Field, int Score)
        {
            gridPrinter.PrintField(Field, grid, Score);
        }

    }
}

