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

namespace ResourceDicts_Test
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

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var ui = sender as FrameworkElement;
            if (ui == null)
                return;
            
            //查找当前字典的资源
            var solid = ui.Resources["mysolid"] as SolidColorBrush;

            //查找继承树上的字典的资源
            var solid1 = ui.FindResource("mysolid") as SolidColorBrush;
            
            int state = (solid == null ? 0 : 1) + (solid1 == null ? 0 : 2);

            switch(state)
            {
                case 0:
                    return;
                    

                case 1:
                    if(solid.Color == Colors.Blue)
                    {
                        solid.Color = Colors.Red;
                    }
                    else
                        solid.Color = Colors.Blue;
                    //this.Resources["mysolid"] = solid;
                    break;

                case 2:
                    if (solid1.Color == Colors.DeepPink)
                    {
                        solid1.Color = Colors.Gray;
                    }
                    else
                        solid1.Color = Colors.DeepPink;
                    //this.Resources["mysolid"] = solid;
                    break;

                
            }



        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            var ui = sender as FrameworkElement;
            if (ui == null)
                return;
            //查找继承树上的字典的资源
            var solid1 = ui.FindResource("testsolid") as SolidColorBrush;
            if(solid1 == null)
                return;

            //改变颜色
            if (solid1.Color == Colors.Green)
            {
                solid1.Color = Colors.GreenYellow;
            }
            else
                solid1.Color = Colors.Green;

        }
    }
}