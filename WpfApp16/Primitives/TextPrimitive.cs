using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfApp16.Primitives
{
    /// <summary>
    /// Примитив текста
    /// </summary>
    public class TextPrimitive : GraphicPrimitive
    {
        /// <summary>
        /// Текстовая строка
        /// </summary>
        public string Text { get; set; }

        /// <summary>
        /// Размер шрифта
        /// </summary>
        public double FontSize { get; set; }

        /// <summary>
        /// Конструктор
        /// </summary>
        public TextPrimitive() : base()
        {
            Text = "";
            FontSize = 12;
        }

        /// <summary>
        /// Конструктор с параметрами
        /// </summary>
        public TextPrimitive(Point position, string text, Brush color, double fontSize)
            : base()
        {
            Position = position;
            Text = text;
            Color = color;
            FontSize = fontSize;
        }

        /// <summary>
        /// Отрисовка текста на холсте
        /// </summary>
        public override void Draw(Canvas canvas)
        {
            TextBlock textBlock = new TextBlock
            {
                Text = Text,
                Foreground = Color,
                FontSize = FontSize
            };
            textBlock.Margin = new Thickness(Position.X, Position.Y, 0, 0);
            canvas.Children.Add(textBlock);
        }

        /// <summary>
        /// Создание копии текста
        /// </summary>
        public override GraphicPrimitive Clone()
        {
            return new TextPrimitive(Position, Text, Color, FontSize);
        }
    }
}

