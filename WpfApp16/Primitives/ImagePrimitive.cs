using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WpfApp16.Primitives
{
    /// <summary>
    /// Примитив изображения
    /// </summary>
    public class ImagePrimitive : GraphicPrimitive
    {
        /// <summary>
        /// Путь к файлу изображения
        /// </summary>
        public string ImagePath { get; set; }

        /// <summary>
        /// Ширина изображения
        /// </summary>
        public double Width { get; set; }

        /// <summary>
        /// Высота изображения
        /// </summary>
        public double Height { get; set; }

        /// <summary>
        /// Конструктор
        /// </summary>
        public ImagePrimitive() : base()
        {
            ImagePath = "";
            Width = 100;
            Height = 100;
        }

        /// <summary>
        /// Конструктор с параметрами
        /// </summary>
        public ImagePrimitive(Point position, string imagePath, double width, double height)
            : base()
        {
            Position = position;
            ImagePath = imagePath;
            Width = width;
            Height = height;
        }

        /// <summary>
        /// Отрисовка изображения на холсте
        /// </summary>
        public override void Draw(Canvas canvas)
        {
            try
            {
                ImageBrush brush = new ImageBrush();
                brush.ImageSource = new BitmapImage(new Uri(ImagePath, UriKind.RelativeOrAbsolute));
                
                Rectangle rect = new Rectangle
                {
                    Width = Width,
                    Height = Height,
                    Fill = brush
                };
                Canvas.SetLeft(rect, Position.X);
                Canvas.SetTop(rect, Position.Y);
                canvas.Children.Add(rect);
            }
            catch (Exception)
            {
                // В случае ошибки загрузки изображения ничего не делаем
            }
        }

        /// <summary>
        /// Создание копии изображения
        /// </summary>
        public override GraphicPrimitive Clone()
        {
            return new ImagePrimitive(Position, ImagePath, Width, Height);
        }
    }
}

