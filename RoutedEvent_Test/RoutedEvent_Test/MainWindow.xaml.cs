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

namespace RoutedEvent_Test
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            //string str="";
            //if (sender is Button)
            //{
            //    str = "Button";
            //}
            //else
            //if (sender is StackPanel)
            //{
            //    str = "StackPanel";
            //}
            //else
            //if (sender is Grid)
            //{
            //    str = "Grid";
            //}
            //else
            //if (sender is Window)
            //{
            //    str = "Window";
            //}

            //textMessage.Text += str + "\n";
            //textMessage.Text += $"ClickEvent Name: {e.RoutedEvent.Name}\n";
            //textMessage.Text += $"RoutingStrategy: {e.RoutedEvent.RoutingStrategy}\n";
            //textMessage.Text += $"HandlerType: {e.RoutedEvent.HandlerType}\n";
            //textMessage.Text += $"OwnerType: {e.RoutedEvent.OwnerType}\n\n";
        }

        private void Button_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            string str = "";
            if (sender is Button)
            {
                str = "Button";
            }
            else
            if (sender is StackPanel)
            {
                str = "StackPanel";
            }
            else
            if (sender is Grid)
            {
                str = "Grid";
            }
            else
            if (sender is Window)
            {
                str = "Window";
            }

            textMessage1.Text += str + "\n";
            textMessage1.Text += $"ClickEvent Name: {e.RoutedEvent.Name}\n";
            textMessage1.Text += $"RoutingStrategy: {e.RoutedEvent.RoutingStrategy}\n";
            textMessage1.Text += $"HandlerType: {e.RoutedEvent.HandlerType}\n";
            textMessage1.Text += $"OwnerType: {e.RoutedEvent.OwnerType}\n\n";
        }
    }
}