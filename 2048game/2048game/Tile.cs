using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2048game
{
    internal class Tile
    {
        public int Value { get;  set; }
        public bool WasMerged { get; set; } = false;
        public Tile() { }
        public Tile(int value)
        {
            Value = value;
        }   
    }
}
