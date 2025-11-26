using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2048game
{
    internal class RandoTileCreator: IAddRandomTile
    {
        public void AddRandomTile(Tile[,] Field, ITileFabric tileFabric)
        {
            List<(int, int)> emptyCells = new List<(int, int)>();
            int size = Field.GetLength(0);
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    if (Field[i, j] == null)
                    {
                        emptyCells.Add((i, j));
                    }
                }
            }
            if (emptyCells.Count > 0)
            {
                Random random = new Random();
                var (row, col) = emptyCells[random.Next(emptyCells.Count)];
                Field[row, col] = tileFabric.Create();
            }
        }
    }
}
