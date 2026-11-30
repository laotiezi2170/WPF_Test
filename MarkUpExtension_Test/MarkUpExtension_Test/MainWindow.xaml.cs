using System.Runtime.CompilerServices;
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

namespace MarkUpExtension_Test
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            //InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Resources["StaticBrush"] = new SolidColorBrush(Colors.DarkRed);
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            this.Resources["DyBrush"] = new SolidColorBrush(Colors.DarkRed);
        }
    }

    internal partial class MyWindow : Window
    {
        public MyWindow()
        {
            InitializeComponent();
            this.Title = "测试x:class的窗口";
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Resources["StaticBrush"] = new SolidColorBrush(Colors.DarkRed);
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            this.Resources["DyBrush"] = new SolidColorBrush(Colors.DarkRed);
        }
    }

    public class MyButton : Button
    {
        MyButton()
        {
            this.Click += MyClick;
        }

        public void MyClick(object o, RoutedEventArgs r)
        {
            this.Content = "现在触发了";
        }
    }


}