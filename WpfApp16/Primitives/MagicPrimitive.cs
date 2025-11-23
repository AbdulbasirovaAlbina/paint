using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace WpfApp16.Primitives
{
    /// <summary>
    /// Примитив специального эффекта "волшебная пыль"
    /// </summary>
    public class MagicPrimitive : GraphicPrimitive
    {
        /// <summary>
        /// Цвет эффекта
        /// </summary>
        public Brush EffectColor { get; set; }

        /// <summary>
        /// Конструктор
        /// </summary>
        public MagicPrimitive() : base()
        {
            EffectColor = GetRandomColor();
        }

        /// <summary>
        /// Конструктор с параметрами
        /// </summary>
        public MagicPrimitive(Point position) : base()
        {
            Position = position;
            EffectColor = GetRandomColor();
        }

        /// <summary>
        /// Получение случайного цвета
        /// </summary>
        private Brush GetRandomColor()
        {
            Random r = new Random();
            Brush[] colors = {
                Brushes.SpringGreen, Brushes.Green, Brushes.Gold, Brushes.Red,
                Brushes.HotPink, Brushes.Yellow, Brushes.Blue, Brushes.Lavender,
                Brushes.SeaGreen, Brushes.Orange, Brushes.Goldenrod, Brushes.LightPink,
                Brushes.DeepPink, Brushes.DeepSkyBlue
            };
            return colors[r.Next(colors.Length)];
        }

        /// <summary>
        /// Отрисовка эффекта на холсте
        /// </summary>
        public override void Draw(Canvas canvas)
        {
            // Создаем 4 пересекающиеся линии для эффекта
            Line l1 = new Line
            {
                X1 = Position.X,
                Y1 = Position.Y,
                X2 = Position.X + 10,
                Y2 = Position.Y + 10,
                Stroke = EffectColor,
                StrokeThickness = 1
            };
            canvas.Children.Add(l1);

            Line l2 = new Line
            {
                X1 = Position.X + 5,
                Y1 = Position.Y,
                X2 = Position.X + 5,
                Y2 = Position.Y + 10,
                Stroke = EffectColor,
                StrokeThickness = 1
            };
            canvas.Children.Add(l2);

            Line l3 = new Line
            {
                X1 = Position.X,
                Y1 = Position.Y + 5,
                X2 = Position.X + 10,
                Y2 = Position.Y + 10,
                Stroke = EffectColor,
                StrokeThickness = 1
            };
            canvas.Children.Add(l3);

            Line l4 = new Line
            {
                X1 = Position.X,
                Y1 = Position.Y + 10,
                X2 = Position.X + 10,
                Y2 = Position.Y,
                Stroke = EffectColor,
                StrokeThickness = 1
            };
            canvas.Children.Add(l4);
        }

        /// <summary>
        /// Создание копии эффекта
        /// </summary>
        public override GraphicPrimitive Clone()
        {
            return new MagicPrimitive(Position);
        }
    }
}

