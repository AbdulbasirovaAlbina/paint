using System.Windows;
using System.Windows.Media;
using WpfApp16.Objects;
using WpfApp16.Primitives;

namespace WpfApp16.Tools
{
    /// <summary>
    /// Инструмент кисти для рисования линий
    /// </summary>
    public class BrushTool : DrawingTool
    {
        private Point lastPoint;
        private bool isDrawing;
        private Brush color;
        private double thickness;

        /// <summary>
        /// Конструктор
        /// </summary>
        public BrushTool(Brush color, double thickness)
        {
            this.color = color;
            this.thickness = thickness;
            isDrawing = false;
        }

        /// <summary>
        /// Установка цвета кисти
        /// </summary>
        public void SetColor(Brush newColor)
        {
            color = newColor;
        }

        /// <summary>
        /// Установка толщины кисти
        /// </summary>
        public void SetThickness(double newThickness)
        {
            thickness = newThickness;
        }

        /// <summary>
        /// Обработка нажатия мыши
        /// </summary>
        public override void OnMouseDown(Point position)
        {
            lastPoint = position;
            isDrawing = true;
            currentObject = new GraphicObject();
        }

        /// <summary>
        /// Обработка движения мыши
        /// </summary>
        public override GraphicObject OnMouseMove(Point position)
        {
            if (isDrawing)
            {
                LinePrimitive line = new LinePrimitive(lastPoint, position, color, thickness);
                currentObject.AddPrimitive(line);
                lastPoint = position;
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

