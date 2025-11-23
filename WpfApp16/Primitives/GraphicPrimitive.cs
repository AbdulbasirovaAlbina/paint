using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfApp16.Primitives
{
    /// <summary>
    /// Базовый абстрактный класс для всех графических примитивов
    /// </summary>
    public abstract class GraphicPrimitive
    {
        /// <summary>
        /// Цвет примитива
        /// </summary>
        public Brush Color { get; set; }

        /// <summary>
        /// Толщина линии/обводки
        /// </summary>
        public double Thickness { get; set; }

        /// <summary>
        /// Позиция примитива на холсте
        /// </summary>
        public Point Position { get; set; }

        /// <summary>
        /// Конструктор базового класса
        /// </summary>
        protected GraphicPrimitive()
        {
            Color = Brushes.Black;
            Thickness = 1.0;
            Position = new Point(0, 0);
        }

        /// <summary>
        /// Абстрактный метод отрисовки примитива на холсте
        /// </summary>
        /// <param name="canvas">Холст для отрисовки</param>
        public abstract void Draw(Canvas canvas);

        /// <summary>
        /// Создание копии примитива
        /// </summary>
        /// <returns>Копия примитива</returns>
        public abstract GraphicPrimitive Clone();
    }
}

