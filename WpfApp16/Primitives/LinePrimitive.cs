using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace WpfApp16.Primitives
{
    /// <summary>
    /// Примитив линии
    /// </summary>
    public class LinePrimitive : GraphicPrimitive
    {
        /// <summary>
        /// Начальная точка линии
        /// </summary>
        public Point StartPoint { get; set; }

        /// <summary>
        /// Конечная точка линии
        /// </summary>
        public Point EndPoint { get; set; }

        /// <summary>
        /// Конструктор
        /// </summary>
        public LinePrimitive() : base()
        {
            StartPoint = new Point(0, 0);
            EndPoint = new Point(0, 0);
        }

        /// <summary>
        /// Конструктор с параметрами
        /// </summary>
        public LinePrimitive(Point startPoint, Point endPoint, Brush color, double thickness)
            : base()
        {
            StartPoint = startPoint;
            EndPoint = endPoint;
            Color = color;
            Thickness = thickness;
        }

        /// <summary>
        /// Отрисовка линии на холсте
        /// </summary>
        public override void Draw(Canvas canvas)
        {
            Line line = new Line
            {
                X1 = StartPoint.X,
                Y1 = StartPoint.Y,
                X2 = EndPoint.X,
                Y2 = EndPoint.Y,
                Stroke = Color,
                StrokeThickness = Thickness
            };
            canvas.Children.Add(line);
        }

        /// <summary>
        /// Создание копии линии
        /// </summary>
        public override GraphicPrimitive Clone()
        {
            return new LinePrimitive(StartPoint, EndPoint, Color, Thickness);
        }
    }
}

