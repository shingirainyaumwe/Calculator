using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ShingiCalculator;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private double firstNumber = 0;
    private string operation = "";
    private bool newEntry = true;
    public double taskbarSafeHeight { get; set; }
    public double taskbarSafeWidth { get; set; }
    public double taskbarSafeTop { get; set; }
    public double taskbarSafeLeft { get; set; }
    public bool winState = false;
    public MainWindow()
    {
        InitializeComponent();
        DataContext = this;
        taskbarSafeHeight = SystemParameters.WorkArea.Height;
        taskbarSafeWidth = SystemParameters.WorkArea.Width;
        taskbarSafeTop = SystemParameters.WorkArea.Top;
        taskbarSafeLeft = SystemParameters.WorkArea.Left;
    }

    private void TitleBar_MouseDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton == MouseButton.Left)
            DragMove();
    }

    private void Minimize_Click(object sender, RoutedEventArgs e) =>
        WindowState = WindowState == WindowState.Minimized ?
        WindowState.Normal : WindowState.Minimized;

    private void Maximize_Click(object sender, RoutedEventArgs e)
    {
        if (winState)
        {
            Width = 340;
            Height = 520;
            winState = false;
        }
        else
        {
            Top = taskbarSafeTop;
            Left = taskbarSafeLeft;
            Height = SystemParameters.WorkArea.Height;
            Width = SystemParameters.WorkArea.Width;
            Background = new SolidColorBrush(Color.FromRgb(30, 30, 30));
            winState = true;
            //WindowState = WindowState.Maximized;
        }
    }

    private void Close_Click(object sender, RoutedEventArgs e) =>
        Close();

    // Number buttons
    private void Number_Click(object sender, RoutedEventArgs e)
    {
        Button button = (Button)sender;

        if (Display.Text == "0" || newEntry)
        {
            Display.Text = button.Content.ToString();
            newEntry = false;
        }
        else
        {
            Display.Text += button.Content.ToString();
        }
    }

    // Decimal point
    private void Decimal_Click(object sender, RoutedEventArgs e)
    {
        if (newEntry)
        {
            Display.Text = "0.";
            newEntry = false;
        }
        else if (!Display.Text.Contains("."))
        {
            Display.Text += ".";
        }
    }

    // Operator buttons
    private void Operator_Click(object sender, RoutedEventArgs e)
    {
        Button button = (Button)sender;

        firstNumber = Convert.ToDouble(Display.Text);
        operation = button.Content.ToString();
        newEntry = true;
    }

    // Equals
    private void Equals_Click(object sender, RoutedEventArgs e)
    {
        double secondNumber = Convert.ToDouble(Display.Text);
        //double result = 0;

        double? result = operation switch
        {
            "+" => firstNumber +secondNumber,
            "-" => firstNumber -secondNumber,
            "*" => firstNumber *secondNumber,
            "/" =>secondNumber != 0 ? firstNumber /secondNumber : null,
            _ => null
        };

        //switch (operation)
        //{
        //    case "+":
        //        result = firstNumber + secondNumber;
        //        break;

        //    case "-":
        //        result = firstNumber - secondNumber;
        //        break;

        //    case "*":
        //        result = firstNumber * secondNumber;
        //        break;

        //    case "/":
        //        if (secondNumber != 0)
        //            result = firstNumber / secondNumber;
        //        else
        //        {
        //            MessageBox.Show("Cannot divide by zero.");
        //            return;
        //        }
        //        break;
        //}

        Display.Text = result.ToString();
        newEntry = true;
    }

    // Clear
    private void Clear_Click(object sender, RoutedEventArgs e)
    {
        Display.Text = "0";
        firstNumber = 0;
        operation = "";
        newEntry = true;
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        //Remove last character from display
        if (!string.IsNullOrEmpty(Display.Text) && Display.Text.Length > 1) {
            Display.Text = Display.Text.Substring(0, Display.Text.Length - 1);
        } else
        {
            Display.Text = "0";
        }
    }

    private void FloatPoint_Click(object sender, RoutedEventArgs e)
    {
        // Only add a decimal point if there isn't one already in the current number
        if (!Display.Text.Contains("."))
        {
            Display.Text += ".";
        }
    }

    private void PlusMinus_Click(object sender, RoutedEventArgs e)
    {
        // Work in progress
    }
}