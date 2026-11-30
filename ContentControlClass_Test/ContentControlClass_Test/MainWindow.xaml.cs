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

namespace ContentControlClass_Test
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

        private void enterBtu_Click(object sender, RoutedEventArgs e)
        {
            //获取按钮
            var send = sender as Button;
            if (send == null)
                return;
            //更改显示并失效
            send.Content = "Enter被按下";
            send.IsEnabled = false;
        }

        private void escBtu_Click(object sender, RoutedEventArgs e)
        {
            //获取按钮
            var send = sender as Button;
            if (send == null)
                return;
            //更改显示并失效
            send.Content = "Esc被按下";
            send.IsEnabled = false;
        }
    }
}