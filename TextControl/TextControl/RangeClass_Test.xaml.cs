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
    /// RangeClass_Test.xaml 的交互逻辑
    /// </summary>
    public partial class RangeClass_Test : Window
    {
        public RangeClass_Test()
        {
            InitializeComponent();
        }

        
        private void Slider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            var send  = sender as Slider;
            if (send == null || this.valueLab == null )
                return;
           this.valueLab.Content = send.Value;
        }

        private void RepeatButton_Click(object sender, RoutedEventArgs e)
        {
            var send = sender as RepeatButton;
            if (send == null || progress == null || this.valueLab2 == null )
                return;
            progress.Value += 3;
            valueLab2.Content = progress.Value.ToString() + '%';
        }
    }
}
