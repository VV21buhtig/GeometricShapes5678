using System.Windows;
using System.Windows.Controls;
using GeometricShapes.Factories;

namespace GeometricShapes.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void ColorComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            figuresPanel.Children.Clear();

            if (colorComboBox.SelectedItem is not ComboBoxItem selectedItem)
                return;

            CircleCreator circleCreator;
            SquareCreator squareCreator;
            TriangleCreator triangleCreator;

            switch (selectedItem.Content.ToString())
            {
                case "Красный":
                    circleCreator = new RedCircleCreator();
                    squareCreator = new RedSquareCreator();
                    triangleCreator = new RedTriangleCreator();
                    break;
                case "Синий":
                    circleCreator = new BlueCircleCreator();
                    squareCreator = new BlueSquareCreator();
                    triangleCreator = new BlueTriangleCreator();
                    break;
                case "Зелёный":
                    circleCreator = new GreenCircleCreator();
                    squareCreator = new GreenSquareCreator();
                    triangleCreator = new GreenTriangleCreator();
                    break;
                default:
                    return;
            }

            figuresPanel.Children.Add(circleCreator.CreateCircle().CreateUIElement());
            figuresPanel.Children.Add(squareCreator.CreateSquare().CreateUIElement());
            figuresPanel.Children.Add(triangleCreator.CreateTriangle().CreateUIElement());
        }
    }
}