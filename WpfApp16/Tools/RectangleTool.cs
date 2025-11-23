using System.Windows;
using System.Windows.Media;
using WpfApp16.Objects;
using WpfApp16.Primitives;

namespace WpfApp16.Tools
{
    /// <summary>
    /// Инструмент для создания прямоугольников
    /// </summary>
    public class RectangleTool : DrawingTool
    {
        private Point startPoint;
        private bool isDrawing;
        private Brush color;
        private double size;

        /// <summary>
        /// Конструктор
        /// </summary>
        public RectangleTool(Brush color, double size)
        {
            this.color = color;
            this.size = size;
            isDrawing = false;
        }

        /// <summary>
        /// Установка цвета
        /// </summary>
        public void SetColor(Brush newColor)
        {
            color = newColor;
        }

        /// <summary>
        /// Установка размера
        /// </summary>
        public void SetSize(double newSize)
        {
            size = newSize;
        }

        /// <summary>
        /// Обработка нажатия мыши
        /// </summary>
        public override void OnMouseDown(Point position)
        {
            startPoint = position;
            isDrawing = true;
        }

        /// <summary>
        /// Обработка движения мыши
        /// </summary>
        public override GraphicObject OnMouseMove(Point position)
        {
            if (isDrawing)
            {
                RectanglePrimitive rect = new RectanglePrimitive(
                    position, size, size, color, 0);
                currentObject = new GraphicObject();
                currentObject.AddPrimitive(rect);
                return currentObject;
            }
            return null;
        }

        /// <summary>
        /// Обработка отпускания мыши
        /// </summary>
        public override GraphicObject OnMouseUp(Point position)
        {
            isDrawing = false;
            return currentObject;
        }
    }
}

