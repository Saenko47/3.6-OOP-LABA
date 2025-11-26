using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2048game
{
    internal class TileFabric: ITileFabric
    {
        private Random random = new Random();

        public Tile Create()
        {
            int value = random.Next(0, 10) < 9 ? 2 : 4;
            return new Tile(value);
        }
    }
}
