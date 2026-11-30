using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace ControlClass_Test
{
    /// <summary>
    /// Button_Test.xaml 的交互逻辑
    /// </summary>
    public partial class Button_Test : Window
    {
        public Button_Test()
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

        int value = 0;
        private void RepeatButton_Click(object sender, RoutedEventArgs e)
        {
            var send = sender as RepeatButton;
            if (send == null)
                return;
            send.Content = '+' + value.ToString();
            value++;
        }
    }
}
