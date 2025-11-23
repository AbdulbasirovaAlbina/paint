using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace WpfApp16.Primitives
{
    /// <summary>
    /// Примитив прямоугольника
    /// </summary>
    public class RectanglePrimitive : GraphicPrimitive
    {
        /// <summary>
        /// Ширина прямоугольника
        /// </summary>
        public double Width { get; set; }

        /// <summary>
        /// Высота прямоугольника
        /// </summary>
        public double Height { get; set; }

        /// <summary>
        /// Конструктор
        /// </summary>
        public RectanglePrimitive() : base()
        {
            Width = 10;
            Height = 10;
        }

        /// <summary>
        /// Конструктор с параметрами
        /// </summary>
        public RectanglePrimitive(Point position, double width, double height, Brush color, double thickness)
            : base()
        {
            Position = position;
            Width = width;
            Height = height;
            Color = color;
            Thickness = thickness;
        }

        /// <summary>
        /// Отрисовка прямоугольника на холсте
        /// </summary>
        public override void Draw(Canvas canvas)
        {
            Rectangle rect = new Rectangle
            {
                Width = Width,
                Height = Height,
                Fill = Color,
                Stroke = Color,
                StrokeThickness = Thickness
            };
            Canvas.SetLeft(rect, Position.X);
            Canvas.SetTop(rect, Position.Y);
            canvas.Children.Add(rect);
        }

        /// <summary>
        /// Создание копии прямоугольника
        /// </summary>
        public override GraphicPrimitive Clone()
        {
            return new RectanglePrimitive(Position, Width, Height, Color, Thickness);
        }
    }
}

