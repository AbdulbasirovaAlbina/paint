using System.Collections.Generic;
using System.Windows.Controls;
using WpfApp16.Objects;

namespace WpfApp16.Objects
{
    /// <summary>
    /// Менеджер для управления графическими объектами на холсте
    /// </summary>
    public class DrawingCanvas
    {
        /// <summary>
        /// Список графических объектов
        /// </summary>
        public List<GraphicObject> Objects { get; private set; }

        /// <summary>
        /// Конструктор
        /// </summary>
        public DrawingCanvas()
        {
            Objects = new List<GraphicObject>();
        }

        /// <summary>
        /// Добавление графического объекта
        /// </summary>
        /// <param name="obj">Объект для добавления</param>
        public void AddObject(GraphicObject obj)
        {
            if (obj != null)
            {
                Objects.Add(obj);
            }
        }

        /// <summary>
        /// Удаление графического объекта
        /// </summary>
        /// <param name="obj">Объект для удаления</param>
        public void RemoveObject(GraphicObject obj)
        {
            Objects.Remove(obj);
        }

        /// <summary>
        /// Отрисовка всех объектов на холсте
        /// </summary>
        /// <param name="canvas">Холст для отрисовки</param>
        public void Render(Canvas canvas)
        {
            canvas.Children.Clear();
            foreach (var obj in Objects)
            {
                obj.Draw(canvas);
            }
        }

        /// <summary>
        /// Очистка холста от всех объектов
        /// </summary>
        public void Clear()
        {
            Objects.Clear();
        }
    }
}

