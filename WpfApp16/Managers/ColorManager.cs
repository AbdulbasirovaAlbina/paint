using System.Windows.Media;

namespace WpfApp16.Managers
{
    /// <summary>
    /// Менеджер для управления цветами и палитрой
    /// </summary>
    public class ColorManager
    {
        /// <summary>
        /// Текущий выбранный цвет
        /// </summary>
        public Brush CurrentColor { get; private set; }

        /// <summary>
        /// Конструктор
        /// </summary>
        public ColorManager()
        {
            CurrentColor = Brushes.Black;
        }

        /// <summary>
        /// Установка цвета из стандартной палитры
        /// </summary>
        /// <param name="color">Цвет из палитры</param>
        public void SetColor(Brush color)
        {
            CurrentColor = color;
        }

        /// <summary>
        /// Установка цвета из RGB компонентов
        /// </summary>
        /// <param name="r">Красный компонент (0-255)</param>
        /// <param name="g">Зеленый компонент (0-255)</param>
        /// <param name="b">Синий компонент (0-255)</param>
        public void SetColor(byte r, byte g, byte b)
        {
            CurrentColor = new SolidColorBrush(Color.FromRgb(r, g, b));
        }

        /// <summary>
        /// Установка цвета из ARGB компонентов
        /// </summary>
        /// <param name="a">Альфа компонент (0-255)</param>
        /// <param name="r">Красный компонент (0-255)</param>
        /// <param name="g">Зеленый компонент (0-255)</param>
        /// <param name="b">Синий компонент (0-255)</param>
        public void SetColor(byte a, byte r, byte g, byte b)
        {
            CurrentColor = new SolidColorBrush(Color.FromArgb(a, r, g, b));
        }

        /// <summary>
        /// Получение текущего цвета как SolidColorBrush
        /// </summary>
        public SolidColorBrush GetSolidColorBrush()
        {
            return CurrentColor as SolidColorBrush ?? new SolidColorBrush(Colors.Black);
        }
    }
}

