using System.Windows;
using System.Windows.Controls;
using GeometricShapes.Factories;

namespace GeometricShapes.Views
{
    public partial class MainWindow : Window
    {
        private IFigureFactory currentFactory;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void ColorComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            figuresPanel.Children.Clear();

            if (colorComboBox.SelectedItem is not ComboBoxItem selectedItem)
                return;

            switch (selectedItem.Content.ToString())
            {
                case "Красный":
                    currentFactory = new RedFactory();
                    break;
                case "Синий":
                    currentFactory = new BlueFactory();
                    break;
                case "Зелёный":
                    currentFactory = new GreenFactory();
                    break;
                default:
                    return;
            }

            figuresPanel.Children.Add(currentFactory.CreateCircle().CreateUIElement());
            figuresPanel.Children.Add(currentFactory.CreateSquare().CreateUIElement());
            figuresPanel.Children.Add(currentFactory.CreateTriangle().CreateUIElement());
        }
    }
}