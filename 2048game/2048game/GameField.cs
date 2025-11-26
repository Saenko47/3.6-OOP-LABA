using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2048game
{
    internal class GameField
    {
        public readonly ITileFabric tileFabric;
        public readonly IAddRandomTile addRandomTile;
        public readonly ISlide slide;

        public int Score { get; private set; }
        public Tile?[,] Field { get; }
        static public Action<int> OnRight;
        static public void NotifyRight(int value)
        {
            OnRight?.Invoke(value);
        }

        public GameField(int n , ITileFabric tileFabric, IAddRandomTile addRandomTile, ISlide slide)
        {
            Field = new Tile?[n, n];
            this.tileFabric = tileFabric;
            this.addRandomTile = addRandomTile;
            this.slide = slide;
            Score = 0;
            OnRight += OnTileMerged;
        }

        private void OnTileMerged(int value)
        {
            Score += value;
        }
        public void Initialize()
        {
            addRandomTile.AddRandomTile(Field, tileFabric);
            addRandomTile.AddRandomTile(Field, tileFabric);
        }
        public void ResetMergeFlags()
        {
            int size = Field.GetLength(0);
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    if (Field[i, j] != null)
                        Field[i, j]!.WasMerged = false;
                }
            }
        }
        private void CheckGameOver()
        {
            // Check for any empty tiles
            int size = Field.GetLength(0);
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    if (Field[i, j] == null)
                        return; // Game is not over
                }
            }
            // Check for possible merges
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    Tile? currentTile = Field[i, j];
                    // Check right neighbor
                    if (j < size - 1 && currentTile != null && Field[i, j + 1] != null &&
                        currentTile.Value == Field[i, j + 1]!.Value)
                    {
                        return; // Game is not over
                    }
                    // Check bottom neighbor
                    if (i < size - 1 && currentTile != null && Field[i + 1, j] != null &&
                        currentTile.Value == Field[i + 1, j]!.Value)
                    {
                        return; // Game is not over
                    }
                }
            }
            // If no empty tiles and no possible merges, game is over
            RestartGame();
        }
        private void RestartGame()
        {
            int size = Field.GetLength(0);
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    Field[i, j] = null;
                }
            }
            Initialize();
        }
        private void GameChecker() 
        {
            CheckGameOver();
            addRandomTile.AddRandomTile(Field, tileFabric);
            ResetMergeFlags();
        }
        public void MoveLeft()
        {
            slide.SlideTiles(0, -1, Field);
            GameChecker();
        }

        public void MoveRight()
        {
            slide.SlideTiles(0, 1, Field);
            GameChecker();
        }

        public void MoveUp()
        {
            slide.SlideTiles(-1, 0, Field);
            GameChecker();
        }

        public void MoveDown()
        {
            slide.SlideTiles(1, 0, Field);
            GameChecker();
        }

    }
}
