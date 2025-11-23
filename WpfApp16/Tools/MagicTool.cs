using System.Windows;
using WpfApp16.Objects;
using WpfApp16.Primitives;

namespace WpfApp16.Tools
{
    /// <summary>
    /// Инструмент для создания специальных эффектов "волшебная пыль"
    /// </summary>
    public class MagicTool : DrawingTool
    {
        /// <summary>
        /// Обработка нажатия мыши
        /// </summary>
        public override void OnMouseDown(Point position)
        {
            // Не используется
        }

        /// <summary>
        /// Обработка движения мыши
        /// </summary>
        public override GraphicObject OnMouseMove(Point position)
        {
            MagicPrimitive magic = new MagicPrimitive(position);
            currentObject = new GraphicObject();
            currentObject.AddPrimitive(magic);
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

