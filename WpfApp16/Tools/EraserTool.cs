using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using WpfApp16.Objects;
using WpfApp16.Primitives;

namespace WpfApp16.Tools
{
    /// <summary>
    /// Инструмент ластика для стирания
    /// </summary>
    public class EraserTool : DrawingTool
    {
        private double size;

        /// <summary>
        /// Конструктор
        /// </summary>
        public EraserTool(double size)
        {
            this.size = size;
        }

        /// <summary>
        /// Установка размера ластика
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
            // Ластик не создает объекты, а удаляет их
        }

        /// <summary>
        /// Обработка движения мыши
        /// </summary>
        public override GraphicObject OnMouseMove(Point position)
        {
            // Создаем белый прямоугольник для эффекта стирания
            RectanglePrimitive eraser = new RectanglePrimitive(
                position, size, size, Brushes.White, 0);
            currentObject = new GraphicObject();
            currentObject.AddPrimitive(eraser);
            return currentObject;
        }

        /// <summary>
        /// Обработка отпускания мыши
        /// </summary>
        public override GraphicObject OnMouseUp(Point position)
        {
            return null;
        }
    }
}

