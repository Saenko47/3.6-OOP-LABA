using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2048game
{
    internal interface IAddRandomTile
    {
       public void AddRandomTile(Tile[,] Field, ITileFabric tileFabric);
    }
}
