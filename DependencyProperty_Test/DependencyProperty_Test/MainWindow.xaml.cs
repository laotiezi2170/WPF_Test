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
using System.Windows.Threading;

namespace DependencyProperty_Test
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

    //自定义的依赖属性的类
    public class MySize:Control
    {
        //定义依赖属性
        public static readonly DependencyProperty SizeProperty;

        //注册依赖属性
        static MySize()
        {
            SizeProperty = DependencyProperty.Register(
                nameof(Size),
                typeof(double),
                typeof(MySize),
                new FrameworkPropertyMetadata(5.0, 
                FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender,
                SizeChanged,
                CoerceSize)
                );
        }

        //包装器暴漏给外部调用
        public double Size
        {
            set 
            {
                SetValue( SizeProperty, value );
            }

            get
            {
                return (double)GetValue(SizeProperty);
            }
        }

        //值改变回调
        private static void SizeChanged(DependencyObject d, DependencyPropertyChangedEventArgs baseValue)
        {

        }

        //强制验证回调
        private static object CoerceSize(DependencyObject d, object baseValue)
        {
            if((double )baseValue > 50.0)
            {
                return 50.0;
            }
            else
                return baseValue;
        }

    }

}