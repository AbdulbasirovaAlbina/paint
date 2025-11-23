using System.Collections.Generic;
using System.Windows.Controls;
using WpfApp16.Primitives;

namespace WpfApp16.Objects
{
    /// <summary>
    /// Графический объект - контейнер для примитивов
    /// </summary>
    public class GraphicObject
    {
        /// <summary>
        /// Список графических примитивов, составляющих объект
        /// </summary>
        public List<GraphicPrimitive> Primitives { get; private set; }

        /// <summary>
        /// Конструктор
        /// </summary>
        public GraphicObject()
        {
            Primitives = new List<GraphicPrimitive>();
        }

        /// <summary>
        /// Добавление примитива в объект
        /// </summary>
        /// <param name="primitive">Примитив для добавления</param>
        public void AddPrimitive(GraphicPrimitive primitive)
        {
            if (primitive != null)
            {
                Primitives.Add(primitive);
            }
        }

        /// <summary>
        /// Удаление примитива из объекта
        /// </summary>
        /// <param name="primitive">Примитив для удаления</param>
        public void RemovePrimitive(GraphicPrimitive primitive)
        {
            Primitives.Remove(primitive);
        }

        /// <summary>
        /// Отрисовка всех примитивов объекта на холсте
        /// </summary>
        /// <param name="canvas">Холст для отрисовки</param>
        public void Draw(Canvas canvas)
        {
            foreach (var primitive in Primitives)
            {
                primitive.Draw(canvas);
            }
        }

        /// <summary>
        /// Очистка объекта от всех примитивов
        /// </summary>
        public void Clear()
        {
            Primitives.Clear();
        }
    }
}

