using Microsoft.Win32;
using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using WpfApp16.Managers;
using WpfApp16.Objects;
using WpfApp16.Primitives;
using WpfApp16.Tools;

namespace WpfApp16
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // Менеджеры и настройки
        private ColorManager colorManager;
        private Settings settings;
        private DrawingCanvas drawingCanvas;

        // Текущий инструмент
        private DrawingTool currentTool;
        private char currentToolType = 'M'; // M - кисть, L - ластик, K - квадрат, E - круг, S - магия, I - текст, H - изображение

        // Состояние рисования
        private bool isDrawing = false;
        private Point currentPoint = new Point();
        private ImageBrush imageBrush = new ImageBrush();

        public MainWindow()
        {
            InitializeComponent();
            
            // Инициализация менеджеров
            colorManager = new ColorManager();
            settings = new Settings();
            drawingCanvas = new DrawingCanvas();

            // Инициализация инструмента по умолчанию (кисть)
            currentTool = new BrushTool(colorManager.CurrentColor, settings.Thickness);
        }

        private void Canvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDrawing && currentTool != null)
            {
                Point position = e.GetPosition(can);
                GraphicObject obj = currentTool.OnMouseMove(position);
                
                if (obj != null)
                {
                    // Отрисовываем объект напрямую на холст
                    obj.Draw(can);
                }
            }
        }

        private void Can_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
            {
                currentPoint = e.GetPosition(can);
                isDrawing = true;

                // Создаем новый инструмент в зависимости от типа
                CreateCurrentTool();
                
                if (currentTool != null)
                {
                    currentTool.OnMouseDown(currentPoint);
                }
            }
        }

        private void Can_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (currentTool != null)
            {
                Point position = e.GetPosition(can);
                GraphicObject obj = currentTool.OnMouseUp(position);
                
                if (obj != null)
                {
                    // Добавляем объект в коллекцию для возможного сохранения
                    drawingCanvas.AddObject(obj);
                }
            }
            
            isDrawing = false;
        }

        private void CreateCurrentTool()
        {
            switch (currentToolType)
            {
                case 'M': // Кисть
                    currentTool = new BrushTool(colorManager.CurrentColor, settings.Thickness);
                    break;
                case 'L': // Ластик
                    currentTool = new EraserTool(settings.Thickness);
                    break;
                case 'K': // Квадрат
                    currentTool = new RectangleTool(colorManager.CurrentColor, settings.Thickness);
                    break;
                case 'E': // Круг
                    currentTool = new EllipseTool(colorManager.CurrentColor, settings.Thickness);
                    break;
                case 'S': // Магия
                    currentTool = new MagicTool();
                    break;
                case 'I': // Текст
                    currentTool = new TextTool(colorManager.CurrentColor, settings.Thickness, textb.Text);
                    break;
                case 'H': // Изображение
                    // Для изображения используем прямой подход
                    currentTool = null;
                    break;
                default:
                    currentTool = new BrushTool(colorManager.CurrentColor, settings.Thickness);
                    break;
            }
        }

        // Обработчики кнопок инструментов
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            currentToolType = 'L'; // Ластик
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            currentToolType = 'M'; // Кисть
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            can.Children.Clear();
            drawingCanvas.Clear();
        }

        private void Button_Click_5(object sender, RoutedEventArgs e)
        {
            currentToolType = 'I'; // Текст
        }

        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            RadioButton pressed = (RadioButton)sender;
            if (pressed.Content.ToString() == "Magic")
                currentToolType = 'S';
            if (pressed.Content.ToString() == "Square")
                currentToolType = 'K';
            if (pressed.Content.ToString() == "Circle")
                currentToolType = 'E';
        }

        // Обработчики выбора цвета
        private void Красная_MouseDown(object sender, MouseButtonEventArgs e)
        {
            colorManager.SetColor(Brushes.Red);
            UpdateColorPreview();
        }

        private void Красная_Copy_MouseDown(object sender, MouseButtonEventArgs e)
        {
            colorManager.SetColor(Brushes.Yellow);
            UpdateColorPreview();
        }

        private void Красная_Copy1_MouseDown(object sender, MouseButtonEventArgs e)
        {
            colorManager.SetColor(Brushes.Blue);
            UpdateColorPreview();
        }

        private void Красная_Copy2_MouseDown(object sender, MouseButtonEventArgs e)
        {
            colorManager.SetColor(Brushes.DarkGreen);
            UpdateColorPreview();
        }

        private void Красная_Copy3_MouseDown(object sender, MouseButtonEventArgs e)
        {
            colorManager.SetColor(Brushes.Pink);
            UpdateColorPreview();
        }

        private void Красная_Copy4_MouseDown(object sender, MouseButtonEventArgs e)
        {
            colorManager.SetColor(Brushes.HotPink);
            UpdateColorPreview();
        }

        private void Красная_Copy5_MouseDown(object sender, MouseButtonEventArgs e)
        {
            colorManager.SetColor(Brushes.Teal);
            UpdateColorPreview();
        }

        private void Красная_Copy6_MouseDown(object sender, MouseButtonEventArgs e)
        {
            colorManager.SetColor(Brushes.Crimson);
            UpdateColorPreview();
        }

        private void Красная_Copy8_MouseDown(object sender, MouseButtonEventArgs e)
        {
            colorManager.SetColor(Brushes.Chocolate);
            UpdateColorPreview();
        }

        private void Красная_Copy9_MouseDown(object sender, MouseButtonEventArgs e)
        {
            colorManager.SetColor(Brushes.Orange);
            UpdateColorPreview();
        }

        private void Красная_Copy10_MouseDown(object sender, MouseButtonEventArgs e)
        {
            colorManager.SetColor(Brushes.DarkGoldenrod);
            UpdateColorPreview();
        }

        private void Красная_Copy11_MouseDown(object sender, MouseButtonEventArgs e)
        {
            colorManager.SetColor(Brushes.NavajoWhite);
            UpdateColorPreview();
        }

        private void Красная_Copy12_MouseDown(object sender, MouseButtonEventArgs e)
        {
            colorManager.SetColor(Brushes.Khaki);
            UpdateColorPreview();
        }

        private void Красная_Copy13_MouseDown(object sender, MouseButtonEventArgs e)
        {
            colorManager.SetColor(Brushes.Olive);
            UpdateColorPreview();
        }

        private void Красная_Copy14_MouseDown(object sender, MouseButtonEventArgs e)
        {
            colorManager.SetColor(Brushes.GreenYellow);
            UpdateColorPreview();
        }

        private void Красная_Copy15_MouseDown(object sender, MouseButtonEventArgs e)
        {
            colorManager.SetColor(Brushes.LawnGreen);
            UpdateColorPreview();
        }

        private void Красная_Copy16_MouseDown(object sender, MouseButtonEventArgs e)
        {
            colorManager.SetColor(Brushes.DarkSeaGreen);
            UpdateColorPreview();
        }

        private void Красная_Copy17_MouseDown(object sender, MouseButtonEventArgs e)
        {
            colorManager.SetColor(Brushes.ForestGreen);
            UpdateColorPreview();
        }

        private void Красная_Copy18_MouseDown(object sender, MouseButtonEventArgs e)
        {
            colorManager.SetColor(Brushes.PaleGreen);
            UpdateColorPreview();
        }

        private void Красная_Copy19_MouseDown(object sender, MouseButtonEventArgs e)
        {
            colorManager.SetColor(Brushes.MediumAquamarine);
            UpdateColorPreview();
        }

        private void Красная_Copy20_MouseDown(object sender, MouseButtonEventArgs e)
        {
            colorManager.SetColor(Brushes.Turquoise);
            UpdateColorPreview();
        }

        private void Красная_Copy21_MouseDown(object sender, MouseButtonEventArgs e)
        {
            colorManager.SetColor(Brushes.Aqua);
            UpdateColorPreview();
        }

        private void Красная_Copy22_MouseDown(object sender, MouseButtonEventArgs e)
        {
            colorManager.SetColor(Brushes.LightBlue);
            UpdateColorPreview();
        }

        private void Красная_Copy23_MouseDown(object sender, MouseButtonEventArgs e)
        {
            colorManager.SetColor(Brushes.Silver);
            UpdateColorPreview();
        }

        private void Красная_Copy24_MouseDown(object sender, MouseButtonEventArgs e)
        {
            colorManager.SetColor(Brushes.DarkGray);
            UpdateColorPreview();
        }

        private void Красная_Copy25_MouseDown(object sender, MouseButtonEventArgs e)
        {
            colorManager.SetColor(Brushes.LightGray);
            UpdateColorPreview();
        }

        private void Красная_Copy26_MouseDown(object sender, MouseButtonEventArgs e)
        {
            colorManager.SetColor(Brushes.Gray);
            UpdateColorPreview();
        }

        private void Красная_Copy27_MouseDown(object sender, MouseButtonEventArgs e)
        {
            colorManager.SetColor(Brushes.Purple);
            UpdateColorPreview();
        }

        private void Красная_Copy28_MouseDown(object sender, MouseButtonEventArgs e)
        {
            colorManager.SetColor(Brushes.DarkKhaki);
            UpdateColorPreview();
        }

        private void Красная_Copy29_MouseDown(object sender, MouseButtonEventArgs e)
        {
            colorManager.SetColor(Brushes.DeepSkyBlue);
            UpdateColorPreview();
        }

        private void UpdateColorPreview()
        {
            tb.Background = colorManager.CurrentColor;
        }

        // Сохранение и загрузка
        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            SaveFileDialog dlg = new SaveFileDialog();
            dlg.FileName = "savedimage";
            dlg.DefaultExt = ".jpg";
            dlg.Filter = "Image (.jpg)|*.jpg| Png (.png)|*.png|All files (*.*)|*.*";

            Nullable<bool> result = dlg.ShowDialog();

            if (result == true)
            {
                string filename = dlg.FileName;
                int margin = (int)this.can.Margin.Left;
                int width = (int)this.can.ActualWidth - margin;
                int height = (int)this.can.ActualHeight - margin;
                
                RenderTargetBitmap rtb = new RenderTargetBitmap(width, height, 96d, 96d, PixelFormats.Default);
                rtb.Render(can);

                using (FileStream fs = new FileStream(filename, FileMode.Create))
                {
                    BmpBitmapEncoder encoder = new BmpBitmapEncoder();
                    encoder.Frames.Add(BitmapFrame.Create(rtb));
                    encoder.Save(fs);
                }
            }
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dl1 = new OpenFileDialog();
            dl1.FileName = "MYFileSave";
            dl1.DefaultExt = ".jpg";
            dl1.Filter = "Image(.jpg)|*.jpg |Png(.png)|*.png|All files (*.*)|*.*";
            Nullable<bool> result = dl1.ShowDialog();

            if (result == true)
            {
                int width2 = (int)this.can.ActualWidth;
                int height2 = (int)this.can.ActualHeight;
                string filename = dl1.FileName;

                BitmapImage image2 = new BitmapImage();
                imageBrush.ImageSource = new BitmapImage(new Uri(@filename, UriKind.RelativeOrAbsolute));
                image2.BeginInit();
                image2.UriSource = new Uri(@filename, UriKind.RelativeOrAbsolute);
                image2.EndInit();

                int width = (int)image2.Width;
                int height = (int)image2.Height;

                while (width > width2 || height > height2)
                {
                    width = (int)(width / 2);
                    height = (int)(height / 2);
                }

                // Используем примитив изображения
                ImagePrimitive imgPrimitive = new ImagePrimitive(
                    new Point(0, 0), filename, width, height);
                GraphicObject imgObject = new GraphicObject();
                imgObject.AddPrimitive(imgPrimitive);
                imgObject.Draw(can);
                drawingCanvas.AddObject(imgObject);
            }
        }

        private void Button_Click_7(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dl1 = new OpenFileDialog();
            dl1.FileName = "Выбери картинку!";
            dl1.DefaultExt = ".png";
            dl1.Filter = "Image documents (.png)|*.png| JPG (.jpg)|*.jpg";
            Nullable<bool> result = dl1.ShowDialog();
            
            if (result == true)
            {
                string filename = dl1.FileName;
                imageBrush.ImageSource = new BitmapImage(new Uri(@filename, UriKind.RelativeOrAbsolute));
                currentToolType = 'H';
            }
        }

        // Масштабирование
        private void Can_MouseWheel(object sender, MouseWheelEventArgs e)
        {
            settings.Zoom += settings.ZoomSpeed * e.Delta;
            if (settings.Zoom < settings.ZoomMin) { settings.Zoom = settings.ZoomMin; }
            if (settings.Zoom > settings.ZoomMax) { settings.Zoom = settings.ZoomMax; }
            
            Point mousePos = e.GetPosition(can);
            if (settings.Zoom >= 0)
            {
                can.RenderTransform = new ScaleTransform(settings.Zoom, settings.Zoom, mousePos.X, mousePos.Y);
            }
            else
            {
                can.RenderTransform = new ScaleTransform(settings.Zoom, settings.Zoom);
            }
        }

        // Изменение цвета через RGB слайдеры
        private void A_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            Color newcolor = Color.FromArgb(
                Convert.ToByte(a.Value), 
                Convert.ToByte(r.Value), 
                Convert.ToByte(g.Value), 
                Convert.ToByte(b.Value));
            tb.Background = new SolidColorBrush(newcolor);
            colorManager.SetColor(tb.Background);
        }
    }
}
