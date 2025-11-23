using System.Windows;
using WpfApp16.Objects;

namespace WpfApp16.Tools
{
    /// <summary>
    /// Базовый абстрактный класс для всех инструментов рисования
    /// </summary>
    public abstract class DrawingTool
    {
        /// <summary>
        /// Текущий графический объект, создаваемый инструментом
        /// </summary>
        protected GraphicObject currentObject;

        /// <summary>
        /// Обработка нажатия мыши
        /// </summary>
        /// <param name="position">Позиция мыши</param>
        public abstract void OnMouseDown(Point position);

        /// <summary>
        /// Обработка движения мыши
        /// </summary>
        /// <param name="position">Позиция мыши</param>
        /// <returns>Графический объект, созданный инструментом (если есть)</returns>
        public abstract GraphicObject OnMouseMove(Point position);

        /// <summary>
        /// Обработка отпускания мыши
        /// </summary>
        /// <param name="position">Позиция мыши</param>
        /// <returns>Графический объект, созданный инструментом (если есть)</returns>
        public abstract GraphicObject OnMouseUp(Point position);
    }
}

