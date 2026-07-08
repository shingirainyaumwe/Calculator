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
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ShingiCalculator;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public double firstNumber = 0;
    public string operation = "";
    public bool newEntry = true;
    public Button? button = null;
    public double taskbarSafeHeight { get; set; }
    public double taskbarSafeWidth { get; set; }
    public double taskbarSafeTop { get; set; }
    public double taskbarSafeLeft { get; set; }
    public bool winState = false;
    public bool revertNum = false;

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
        } else
        {
            Top = taskbarSafeTop;
            Left = taskbarSafeLeft;
            Height = SystemParameters.WorkArea.Height;
            Width = SystemParameters.WorkArea.Width;
            Background = new SolidColorBrush(Color.FromRgb(30, 30, 30));
            winState = true;
        }
    }

    private void Close_Click(object sender, RoutedEventArgs e) =>
        Close();

    private void Number_Click(object sender, RoutedEventArgs e)
    {
        button = (Button)sender;

        if (Display.Text == "0" || newEntry)
        {
            Display.Text = button.Content.ToString();
            newEntry = false;
        } else
        {
            if (revertNum)
            {
                Display.Text += button.Content.ToString();
                Display.Text = Display.Text.Replace("(", "").Replace("-", "").Replace(")", "");
                Display.Text = "(-" + Display.Text + ")";
            } else
            {
                Display.Text += button.Content.ToString();
            }
        }
    }

    // Decimal point
    private void Decimal_Click(object sender, RoutedEventArgs e)
    {
        if (newEntry)
        {
            Display.Text = "0.";
            newEntry = false;
        } else if (!Display.Text.Contains("."))
        {
            Display.Text += ".";
        }
    }

    private void Operator_Click(object sender, RoutedEventArgs e)
    {
        button = (Button)sender;
        
        if (revertNum == true)
        {
            firstNumber = Convert.ToDouble(Display.Text.Replace("(", "").Replace(")", ""));
        } else
        {
            firstNumber = Convert.ToDouble(Display.Text);
        }

        operation = button.Content.ToString();
        newEntry = true;
    }

    // Equals
    private void Equals_Click(object sender, RoutedEventArgs e)
    {
        double secondNumber = 0;
        if (revertNum == true)
        {
            secondNumber = Convert.ToDouble(Display.Text.Replace("(", "").Replace(")", ""));
        } else
        {
            secondNumber = Convert.ToDouble(Display.Text);
        }

        // double result = 0;

        double? result = operation switch
        {
            "+" => firstNumber + secondNumber,
            "-" => firstNumber - secondNumber,
            "*" => firstNumber * secondNumber,
            "/" => secondNumber != 0 ? firstNumber / secondNumber : null,
            _ => null
        };

        Display.Text = result.ToString();
        newEntry = true;
        revertNum = false;
    }

    private void Clear_Click(object sender, RoutedEventArgs e)
    {
        // Clears 
        Display.Text = "0";
        firstNumber = 0;
        operation = "";
        newEntry = true;
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        // Remove last character from display
        if (!string.IsNullOrEmpty(Display.Text) && Display.Text.Length > 1) {
            Display.Text = Display.Text.Substring(0, Display.Text.Length - 1);
        } else
        {
            Display.Text = "0";
        }
    }

    private void Percentage_Click(object sender, RoutedEventArgs e)
    {
        // Converts whole number to a fraction
        Display.Text = "0." + Display.Text;
    }

    private void PlusMinus_Click(object sender, RoutedEventArgs e)
    {
        if (!string.IsNullOrEmpty(Display.Text))
        {

            string firstNum = firstNumber.ToString();
            if (!string.IsNullOrEmpty(firstNum) && !firstNum.Contains("-"))
            {
                firstNumber = Convert.ToDouble("-" + firstNum);
            }
            else
            {
                firstNum.Replace("-", "");
                firstNumber = Convert.ToDouble(firstNum);
            }

            if (revertNum && Display.Text.Length > 2)
            {
                Display.Text = Display.Text.Substring(2, Display.Text.Length - 3);
                revertNum = false;
            }
            else
            {
                Display.Text = "(-" + Display.Text.Substring(0) + ")";
                revertNum = true;
            }
        }
    }
}