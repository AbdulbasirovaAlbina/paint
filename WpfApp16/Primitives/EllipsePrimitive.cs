using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace WpfApp16.Primitives
{
    /// <summary>
    /// Примитив эллипса
    /// </summary>
    public class EllipsePrimitive : GraphicPrimitive
    {
        /// <summary>
        /// Ширина эллипса
        /// </summary>
        public double Width { get; set; }

        /// <summary>
        /// Высота эллипса
        /// </summary>
        public double Height { get; set; }

        /// <summary>
        /// Конструктор
        /// </summary>
        public EllipsePrimitive() : base()
        {
            Width = 10;
            Height = 10;
        }

        /// <summary>
        /// Конструктор с параметрами
        /// </summary>
        public EllipsePrimitive(Point position, double width, double height, Brush color, double thickness)
            : base()
        {
            Position = position;
            Width = width;
            Height = height;
            Color = color;
            Thickness = thickness;
        }

        /// <summary>
        /// Отрисовка эллипса на холсте
        /// </summary>
        public override void Draw(Canvas canvas)
        {
            Ellipse ellipse = new Ellipse
            {
                Width = Width,
                Height = Height,
                Fill = Color,
                Stroke = Color,
                StrokeThickness = Thickness
            };
            Canvas.SetLeft(ellipse, Position.X);
            Canvas.SetTop(ellipse, Position.Y);
            canvas.Children.Add(ellipse);
        }

        /// <summary>
        /// Создание копии эллипса
        /// </summary>
        public override GraphicPrimitive Clone()
        {
            return new EllipsePrimitive(Position, Width, Height, Color, Thickness);
        }
    }
}

