using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2048game
{
    internal class MoveTiles: ISlide
    {
      
        public void SlideTiles(int rowDir, int colDir, Tile[,] Field)
        {
            int size = Field.GetLength(0);

            int startRow = rowDir == 1 ? size - 1 : 0;
            int endRow = rowDir == 1 ? -1 : size;
            int stepRow = rowDir == 1 ? -1 : 1;

            int startCol = colDir == 1 ? size - 1 : 0;
            int endCol = colDir == 1 ? -1 : size;
            int stepCol = colDir == 1 ? -1 : 1;

            for (int i = startRow; i != endRow; i += stepRow)
            {
                for (int j = startCol; j != endCol; j += stepCol)
                {
                    var current = Field[i, j];
                    if (current == null)
                        continue;

                    int nextRow = i + rowDir;
                    int nextCol = j + colDir;

                    while (nextRow >= 0 && nextRow < size &&
                           nextCol >= 0 && nextCol < size)
                    {
                        var next = Field[nextRow, nextCol];

                        // если следующая клетка пустая — двигаем
                        if (next == null)
                        {
                            Field[nextRow, nextCol] = current;
                            Field[i, j] = null;
                            i = nextRow;
                            j = nextCol;
                            nextRow += rowDir;
                            nextCol += colDir;
                        }
                        // если есть плитка того же значения и она не сливалась — объединяем
                        else if (next.Value == current.Value && !next.WasMerged && !current.WasMerged)
                        {
                            int currentValue = next.Value *= 2; 
                            GameField.NotifyRight(currentValue);
                            next.Value = currentValue;
                            next.WasMerged = true;
                            Field[i, j] = null;
                            break;
                        }
                        else
                        {
                            // нельзя двигаться дальше
                            break;
                        }
                    }
                }
            }

            
           
        }
      

    }
}
