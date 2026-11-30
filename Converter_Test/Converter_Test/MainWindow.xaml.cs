using System.Globalization;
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

namespace Converter_Test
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
    }

    //自定义的转换器
    public class MyConverter : IValueConverter
    {
        //源--目标的调用
        object IValueConverter.Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            
            try
            {
                int v = Convert.ToInt32((string)value) + Convert.ToInt32((string)parameter);
                switch (v)
                {
                    case 1:
                        return HorizontalAlignment.Left;
                        //break;

                    case 2:
                        return HorizontalAlignment.Right;
                        //break;

                    case 3:
                        return HorizontalAlignment.Center;
                        //break;

                    case 4:
                        return HorizontalAlignment.Stretch;
                        //break;
                }

                return HorizontalAlignment.Center;
            }
            catch
            {
                return HorizontalAlignment.Center;
            }
            

            

        }

        //目标--源的调用
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                HorizontalAlignment v = (HorizontalAlignment)value;
                switch (v)
                {
                    case HorizontalAlignment.Left:
                        return 1;
                    //break;

                    case HorizontalAlignment.Right:
                        return 2;
                    //break;

                    case HorizontalAlignment.Center:
                        return 3;
                    //break;

                    case HorizontalAlignment.Stretch:
                        return 4;
                        //break;
                }

                return 3;
            }
            catch
            {
                return 3;
            }
        }
    }
}