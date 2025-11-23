using System.Windows;
using System.Windows.Media;
using WpfApp16.Objects;
using WpfApp16.Primitives;

namespace WpfApp16.Tools
{
    /// <summary>
    /// Инструмент для ввода текста
    /// </summary>
    public class TextTool : DrawingTool
    {
        private Brush color;
        private double fontSize;
        private string text;

        /// <summary>
        /// Конструктор
        /// </summary>
        public TextTool(Brush color, double fontSize, string text)
        {
            this.color = color;
            this.fontSize = fontSize;
            this.text = text;
        }

        /// <summary>
        /// Установка цвета
        /// </summary>
        public void SetColor(Brush newColor)
        {
            color = newColor;
        }

        /// <summary>
        /// Установка размера шрифта
        /// </summary>
        public void SetFontSize(double newFontSize)
        {
            fontSize = newFontSize;
        }

        /// <summary>
        /// Установка текста
        /// </summary>
        public void SetText(string newText)
        {
            text = newText;
        }

        /// <summary>
        /// Обработка нажатия мыши
        /// </summary>
        public override void OnMouseDown(Point position)
        {
            // Не используется для текста
        }

        /// <summary>
        /// Обработка движения мыши
        /// </summary>
        public override GraphicObject OnMouseMove(Point position)
        {
            TextPrimitive textPrimitive = new TextPrimitive(position, text, color, fontSize);
            currentObject = new GraphicObject();
            currentObject.AddPrimitive(textPrimitive);
            return currentObject;
        }

        /// <summary>
        /// Обработка отпускания мыши
        /// </summary>
        public override GraphicObject OnMouseUp(Point position)
        {
            return currentObject;
        }
    }
}

