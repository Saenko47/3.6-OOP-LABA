using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace _2048game
{
    internal class GameController
    {
        private readonly GameField gameField;
        private readonly GameViev gameViev;
        public GameController(GameField gameField, GameViev gameViev)
        {
            this.gameField = gameField;
            this.gameViev = gameViev;
            gameField.Initialize();
            gameViev.PrintField(gameField.Field, gameField.Score);
        }
        private void UpdateView()
        {
            gameViev.PrintField(gameField.Field, gameField.Score);
        }
        public void Move(object sender, KeyEventArgs e) 
        {
            switch (e.Key) 
            { 
            case Key.Left:
                    gameField.MoveLeft();
                    break;
                case Key.Right:
                    gameField.MoveRight();
                    break;
                case Key.Up:
                    gameField.MoveUp();
                    break;
                case Key.Down:
                    gameField.MoveDown();
                    break;
            }
            UpdateView();
        }

    }
}
