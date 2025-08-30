using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Ink;
using System.IO;
using Microsoft.Win32;

namespace _9_lab_XAML
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    /// 
    

    public partial class MainWindow : Window
    {
        public static RoutedCommand MyCommand = new RoutedCommand();
        Brush currentBrush = Brushes.Black;
        SolidColorBrush brush = new SolidColorBrush();
        NextBackButtons undoRedo = new NextBackButtons();
        List<StrokeCollection> st = new List<StrokeCollection>();
        int currentBrushThickness = 1;
        int k = 0;
        bool b = false;
        Point startPoint = new Point();
        Shape currentShape = null;
        MouseButtonState previousMouseEvent = new MouseButtonState();
        string figurs = "";
        public MainWindow()
        {
            InitializeComponent();
            rColor.Fill = currentBrush;
            sBrushThickness.Value = currentBrushThickness;
            mainCanvas.DefaultDrawingAttributes.Width = currentBrushThickness;
            mainCanvas.DefaultDrawingAttributes.Height = currentBrushThickness;
            mainCanvas.DefaultDrawingAttributes.StylusTip = StylusTip.Ellipse;
            MyCommand.InputGestures.Add(new KeyGesture(Key.S, ModifierKeys.Control));
        }

        private void saveMenuItem_Click(object sender, RoutedEventArgs e)
        {
            SaveBitmap(mainCanvas);
        }
        private void SaveBitmap(InkCanvas canvas)
        {
            RenderTargetBitmap renderBitmap = new RenderTargetBitmap(
             (int)canvas.ActualWidth, (int)canvas.ActualHeight,
             96d, 96d, PixelFormats.Pbgra32);
            canvas.Measure(new Size((int)canvas.ActualWidth, (int)canvas.ActualHeight));
            canvas.Arrange(new Rect(new Size((int)canvas.ActualWidth, (int)canvas.ActualHeight)));
            renderBitmap.Render(canvas);
            SaveFileDialog dialog = new SaveFileDialog()
            {
                Filter = "PNG (*.png)|*.png|JPEG (*.jpg)|*.jpg|All(*.*)|*",
                FileName = "picture",
                DefaultExt = "png"
            };
            var DialougeResult = dialog.ShowDialog();
            if (DialougeResult == true)
            {
                var extension = System.IO.Path.GetExtension(dialog.FileName);
                using (FileStream file = File.Create(dialog.FileName))
                {
                    BitmapEncoder encoder = null;
                    switch (extension.ToLower())
                    {
                        case ".jpg":
                            encoder = new JpegBitmapEncoder();
                            break;
                        case ".png":
                            encoder = new PngBitmapEncoder();
                            break;
                        default:
                            throw new ArgumentOutOfRangeException(extension);
                    }
                    encoder.Frames.Add(BitmapFrame.Create(renderBitmap));
                    encoder.Save(file);
                    InvalidateVisual();
                }
            }
        }
        private void openMenuItem_Click(object sender, RoutedEventArgs e)
        {
            OpenBitmap(mainCanvas);
        }
        private void OpenBitmap(InkCanvas canvas)
        {
            OpenFileDialog myOpenFileDialog = new OpenFileDialog();
            if (myOpenFileDialog.ShowDialog() == true)
            {
                ImageBrush imageBrush = new ImageBrush();
                imageBrush.ImageSource = new BitmapImage(new Uri(myOpenFileDialog.FileName, UriKind.Absolute));
                mainCanvas.Background = imageBrush;
            }
        }
        private void mainCanvas_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (b)
            {
                st.Clear();
                b = false;
            }
            if (!b)
            {
                st.Add(mainCanvas.Strokes.Clone());
                k = st.Count + 1;
            }
        }
        private void bElipse_Click(object sender, RoutedEventArgs e)
        {
            figurs = "Elipse";
        }
        private void drawEllipse(MouseEventArgs e)
        {
            var brush123 = new SolidColorBrush();
            brush123.Color = brush.Color;
            Ellipse ellipse = new Ellipse();
            ellipse.Width = Math.Abs(startPoint.X - e.GetPosition(mainCanvas).X);
            ellipse.Height = Math.Abs(startPoint.Y - e.GetPosition(mainCanvas).Y);
            ellipse.Stroke = brush123;
            ellipse.StrokeThickness = currentBrushThickness;
            if (cbFillShape.IsChecked == true)
            {
                ellipse.Fill = brush123;
            }
            if (startPoint.X - e.GetPosition(mainCanvas).X > 0)
            {
                InkCanvas.SetLeft(ellipse, startPoint.X - ellipse.Width);
            }
            else
            {
                InkCanvas.SetLeft(ellipse, startPoint.X);
            }
            if (startPoint.Y - e.GetPosition(mainCanvas).Y > 0)
            {
                InkCanvas.SetTop(ellipse, startPoint.Y - ellipse.Height);
            }
            else
            {
                InkCanvas.SetTop(ellipse, startPoint.Y);
            }
            mainCanvas.Children.Add(ellipse);
            currentShape = ellipse;
        }
        private void bFill_Click(object sender, RoutedEventArgs e)
        {
            figurs = "Fill";
        }
        private void bLine_Click(object sender, RoutedEventArgs e)
        {
            figurs = "Line";
        }
        private void drawLine(MouseEventArgs e)
        {
            var brush123 = new SolidColorBrush();
            brush123.Color = brush.Color;
            Line line = new Line();
            line.Stroke = brush123;
            line.StrokeThickness = currentBrushThickness;
            line.StrokeStartLineCap = PenLineCap.Round;
            line.X1 = startPoint.X;
            line.Y1 = startPoint.Y;
            line.X2 = e.GetPosition(mainCanvas).X;
            line.Y2 = e.GetPosition(mainCanvas).Y;
            if (cbFillShape.IsChecked == true)
            {
                line.Stroke = brush123;
            }
            mainCanvas.Children.Add(line);
            currentShape = line;
        }
        private void bRect_Click(object sender, RoutedEventArgs e)
        {
            figurs = "Rect";
        }
        private void drawRect(MouseEventArgs e)
        {
            var brush123 = new SolidColorBrush();
            brush123.Color = brush.Color;
            Rectangle rect = new Rectangle();
            rect.Width = Math.Abs(startPoint.X - e.GetPosition(mainCanvas).X);
            rect.Height = Math.Abs(startPoint.Y - e.GetPosition(mainCanvas).Y);
            rect.Stroke = brush123;
            rect.StrokeThickness = currentBrushThickness;
            if (cbFillShape.IsChecked == true)
            {
                rect.Fill = brush123;
            }

            if (startPoint.X - e.GetPosition(mainCanvas).X > 0)
            {
                InkCanvas.SetLeft(rect, startPoint.X - rect.Width);
            }
            else
            {
                InkCanvas.SetLeft(rect, startPoint.X);
            }

            if (startPoint.Y - e.GetPosition(mainCanvas).Y > 0)
            {
                InkCanvas.SetTop(rect, startPoint.Y - rect.Height);
            }
            else
            {
                InkCanvas.SetTop(rect, startPoint.Y);
            }
            mainCanvas.Children.Add(rect);
            currentShape = rect;
        }
        private void bRush_Click(object sender, RoutedEventArgs e)
        {
            figurs = "Brush";
        }
        private void sRed_ValueChanged_1(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            brush.Color = Color.FromRgb((byte)sRed.Value, (byte)sGreen.Value, (byte)sBlue.Value);
            currentBrush = brush;
            rColor.Fill = currentBrush;
            mainCanvas.DefaultDrawingAttributes.Color = brush.Color;
        }
        private void bRed_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            currentBrush = button.Background.Clone();
            rColor.Fill = currentBrush;
            SolidColorBrush colorBrush = (SolidColorBrush)currentBrush;
            sRed.Value = colorBrush.Color.R;
            sGreen.Value = colorBrush.Color.G;
            sBlue.Value = colorBrush.Color.B;
            mainCanvas.DefaultDrawingAttributes.Color = colorBrush.Color;

        }
        private void bEraser_Click(object sender, RoutedEventArgs e)
        {
            figurs = "Eraser";
        }
        private void sBrushThickness_ValueChanged_1(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            currentBrushThickness = (int)e.NewValue;       
        }
        private void mainCanvas_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
                currentShape = new Line();
            startPoint = e.GetPosition(mainCanvas);
        }
        private void mainCanvas_MouseEnter(object sender, MouseEventArgs e)
        {
          mainCanvas.DefaultDrawingAttributes.Width = currentBrushThickness;
            mainCanvas.DefaultDrawingAttributes.Height = currentBrushThickness;
        }
        private void mainCanvas_MouseLeave(object sender, MouseEventArgs e)
        {
            mainCanvas.EditingMode = InkCanvasEditingMode.None;
        }
        private void mainCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                mainCanvas.Children.Remove(currentShape);
                switch (figurs)
                {
                    case "Brush":
                        mainCanvas.EditingMode = InkCanvasEditingMode.Ink;
                        break;
                    case "Line":
                        drawLine(e);
                        break;
                    case "Rect":
                        drawRect(e);
                        break;
                    case "Elipse":
                        drawEllipse(e);
                        break;
                    case "Fill":
                        mainCanvas.EditingMode = InkCanvasEditingMode.Select;
                        break;
                    case "Eraser":
                        //mainCanvas.EditingMode = InkCanvasEditingMode.EraseByPoint;
                        mainCanvas.EditingMode = InkCanvasEditingMode.Ink;
                        mainCanvas.DefaultDrawingAttributes.Color = Brushes.White.Color;
                        break;
                }
            }
            else if (e.LeftButton == MouseButtonState.Released && previousMouseEvent == MouseButtonState.Pressed)
            {
                DrawCommand command = new DrawCommand(currentShape, mainCanvas);
                undoRedo.InsertComand(command);
            }
            previousMouseEvent = e.LeftButton;
        }
        private void mainCanvas_MouseUp(object sender, MouseButtonEventArgs e)
        {
            DrawCommand command = new DrawCommand(currentShape, mainCanvas);
            undoRedo.InsertComand(command);
        }
        private void bUndo_Click(object sender, RoutedEventArgs e)
        {
            undoRedo.Undo(1);
            if (!b)
            {
                if (k >= 0)
                    k--;
                if (k == st.Count)
                {
                    if (k == 1)
                    {
                        st.Clear();
                        this.mainCanvas.Strokes.Clear();
                        b = true;
                    }
                    else
                    {
                        mainCanvas.Strokes = st[k - 2];
                        k -= 2;
                    }

                }
                else if (k >= 0)
                {
                    mainCanvas.Strokes = st[k];
                }
            }
        }
        private void bNext_Click(object sender, RoutedEventArgs e)
        {
            undoRedo.Redo(1);
            if (k < st.Count - 1)
            {
                k += 1;
                mainCanvas.Strokes = st[k];
            }
        }

        private void tBrushThickness_TextChanged(object sender, TextChangedEventArgs e)
        {
            string val = (tBrushThickness.Text != "") ? tBrushThickness.Text : "0";
            sBrushThickness.Value = int.Parse(val);
            tBrushThickness.IsEnabled = true;
        }

        private void tBrushThickness_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (tBrushThickness.Text.Length < 3)
            {
                
                e.Handled = "0123456789".IndexOf(e.Text) < 0;
            }
            else tBrushThickness.IsEnabled = false;
        }

        private void mainStr_Click(object sender, RoutedEventArgs e)
        {
            Window1 window1 = new Window1();
            window1.Show();
            this.Close();
        }

        private void clearP_Click(object sender, RoutedEventArgs e)
        {
            mainCanvas.Strokes.Clear();
            mainCanvas.Children.Clear();
        }
    }
    interface ICommand
    {
        void Execute();
        void UnExecute();
    }
    public class DrawCommand : ICommand
    {
        List<StrokeCollection> st = new List<StrokeCollection>();
        int k = 0;
        private Shape shape;
        private InkCanvas canvas;
        public DrawCommand(Shape shape, InkCanvas canvas)
        {

            this.shape = shape;
            this.canvas = canvas;
        }
        public void Execute()
        {
            canvas.Children.Add(this.shape);
        }

        public void UnExecute()
        {
            canvas.Children.Remove(this.shape);
        }
    }
    class NextBackButtons
    {
        private Stack<ICommand> undoCommands = new Stack<ICommand>();
        private Stack<ICommand> redoCommands = new Stack<ICommand>();
        public void InsertComand(ICommand command)
        {
            undoCommands.Push(command);
        }
        public void Undo(int levels)
        {
            for (int i = 1; i <= levels; i++)
            {   
                if (undoCommands.Count != 0)
                {
                    ICommand command = undoCommands.Pop();
                    command.UnExecute();
                    redoCommands.Push(command);
                }
            }
        }
        public void Redo(int levels)
        {
            for (int i = 1; i <= levels; i++)
            {
                if (redoCommands.Count != 0)
                {
                    ICommand command = redoCommands.Pop();
                    command.Execute();
                    undoCommands.Push(command);
                }

            }
        }
    }
}
