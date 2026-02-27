using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;

namespace GeometricShapes.Models
{
    public abstract class Figure
    {
        public Color Color { get; set; }
        public abstract UIElement CreateUIElement(double size = 50);
    }
}