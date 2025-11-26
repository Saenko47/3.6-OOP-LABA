using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace _2048game
{
    internal class GridPrinter:IViev
    {
       private readonly Dictionary<int, string> Colors = new Dictionary<int, string>
        {
            { 0, "#CDC1B4" },
            { 2, "#EEE4DA" },
            { 4, "#EDE0C8" },
            { 8, "#F2B179" },
            { 16, "#F59563" },
            { 32, "#F67C5F" },
            { 64, "#F65E3B" },
            { 128, "#EDCF72" },
            { 256, "#EDCC61" },
            { 512, "#EDC850" },
            { 1024, "#EDC53F" },
            { 2048, "#EDC22E" }
        };
        private void PrintScore(int score, Grid grid)
        {
           
            TextBlock scoreText = new TextBlock
            {
                Text = $"Score: {score}",
                FontSize = 24,
                FontWeight = FontWeights.Bold,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Top,
                Margin = new Thickness(10),
              
            };
            Grid.SetRow(scoreText, grid.RowDefinitions.Count - 1);
            Grid.SetColumnSpan(scoreText, grid.ColumnDefinitions.Count);
            grid.Children.Add(scoreText);



        }
        public void PrintField(Tile[,] Field, Grid grid, int Score)
        {
            int size = Field.GetLength(0);
            grid.Children.Clear();
            grid.RowDefinitions.Clear();
            grid.ColumnDefinitions.Clear();
          
         
            for (int i = 0; i < size; i++)
            {
                grid.RowDefinitions.Add(new RowDefinition());
                grid.ColumnDefinitions.Add(new ColumnDefinition());
            }
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                   int value = Field[i, j]?.Value ?? 0;
                    string hex = Colors.ContainsKey(value) ? Colors[value] : "#CDC1B4";
                    Brush background = (Brush)new BrushConverter().ConvertFromString(hex);
                    TextBlock textBlock = new TextBlock
                    {

                        Text = value.ToString(),
                        HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
                        VerticalAlignment = System.Windows.VerticalAlignment.Center,
                        FontSize = 24,
                       

                    };
                    Border border = new Border
                    {
                        BorderBrush = Brushes.Black,

                        BorderThickness = new Thickness(2),
                        Background = background,
                        Margin = new Thickness(10),
                        Child = textBlock
                    };
                    Grid.SetRow(border, i);
                    Grid.SetColumn(border, j);
                    grid.Children.Add(border);
                    grid.Background = Brushes.BurlyWood;
                   




                }
            }
            grid.RowDefinitions.Add(new RowDefinition());
            PrintScore(Score, grid);
        }
    }
}
