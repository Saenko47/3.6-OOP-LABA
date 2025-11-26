using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _2048game
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
         readonly GameField gameField;
        readonly GameViev gameViev;
        public MainWindow()
        {
            InitializeComponent();
             gameField = new GameField(4, new TileFabric(), new RandoTileCreator(), new MoveTiles());
            gameViev = new GameViev(GameFild, new GridPrinter());
            GameController gameController = new GameController(gameField, gameViev);
            this.KeyDown += gameController.Move;
        }
     
    }
}