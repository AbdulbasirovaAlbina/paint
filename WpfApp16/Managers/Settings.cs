namespace WpfApp16.Managers
{
    /// <summary>
    /// Класс для хранения настроек редактора
    /// </summary>
    public class Settings
    {
        /// <summary>
        /// Толщина линии/кисти
        /// </summary>
        public double Thickness { get; set; }

        /// <summary>
        /// Масштаб отображения
        /// </summary>
        public double Zoom { get; set; }

        /// <summary>
        /// Минимальный масштаб
        /// </summary>
        public double ZoomMin { get; set; }

        /// <summary>
        /// Максимальный масштаб
        /// </summary>
        public double ZoomMax { get; set; }

        /// <summary>
        /// Скорость масштабирования
        /// </summary>
        public double ZoomSpeed { get; set; }

        /// <summary>
        /// Конструктор с настройками по умолчанию
        /// </summary>
        public Settings()
        {
            Thickness = 5.0;
            Zoom = 1.0;
            ZoomMin = 1.0;
            ZoomMax = 5.0;
            ZoomSpeed = 0.001;
        }
    }
}

