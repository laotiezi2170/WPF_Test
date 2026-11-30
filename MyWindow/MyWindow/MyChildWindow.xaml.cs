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
using System.Windows.Shapes;

namespace MyWindow
{
    /// <summary>
    /// MyChildWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MyChildWindow : Window
    {
        public bool ClosingState = false;
        public Window w1;
        
        public MyChildWindow()
        {
            InitializeComponent();
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            ClosingState = true;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            w1.Activate();
        }
    }
}
