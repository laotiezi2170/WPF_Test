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

namespace Canvas_Test
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        /*
        private bool isMove_Rect;
        private Point clickPos_Rect;

        private bool isMove_Ell;
        private Point clickPos_Ell;
        */

        private bool isMove;
        private Point clickPos;
        private UIElement ui;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Canvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            /*
            if(e.OriginalSource is Rectangle)
            {
                isMove_Rect = true;
                rect.CaptureMouse();
                clickPos_Rect = e.GetPosition(this.canvas);
            }

            if (e.OriginalSource is Ellipse)
            {
                isMove_Ell = true;
                ell.CaptureMouse();
                clickPos_Ell = e.GetPosition(this.canvas);
            }
            */
            //转换类型
            var user =  e.OriginalSource as UIElement;
            if (user == null)
                return;
            //设置状态
            isMove = true;
            //设置鼠标跟踪
            user.CaptureMouse();
            //获取鼠标位置
            clickPos = e.GetPosition(canvas);
        }

        private void Canvas_MouseMove(object sender, MouseEventArgs e)
        {
            /*
            if (isMove_Rect)
            {
                //获取当前位置
                Point curPos = e.GetPosition((this.canvas));
                //计算移动的位置
                double x = curPos.X - clickPos_Rect.X;
                double y = curPos.Y - clickPos_Rect.Y;
                //写入偏移位置
                Canvas.SetLeft(rect, x + Canvas.GetLeft(rect));
                Canvas.SetTop(rect, y + Canvas.GetTop(rect));
                clickPos_Rect = curPos;
            }

            if (isMove_Ell)
            {
                //获取当前位置
                Point curPos = e.GetPosition((this.canvas));
                //计算移动的位置
                double x = curPos.X - clickPos_Ell.X;
                double y = curPos.Y - clickPos_Ell.Y;
                //写入偏移位置
                Canvas.SetLeft(ell, x + Canvas.GetLeft(ell));
                Canvas.SetTop(ell, y + Canvas.GetTop(ell));
                clickPos_Ell = curPos;
            }
            */
            var e1 = e.OriginalSource as UIElement;
            //判断鼠标是否点击
            if (!isMove)
                return;
            //获取鼠标当前位置
            //计算偏移
            Point curPos = e.GetPosition(canvas);
            double x = curPos.X - clickPos.X;
            double y = curPos.Y - clickPos.Y;
            //写入偏移
            Canvas.SetLeft(e1, x + Canvas.GetLeft(e1));
            Canvas.SetTop(e1, y + Canvas.GetTop(e1));

            clickPos = e.GetPosition(canvas);
        }

        private void Canvas_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            /*
            if (e.OriginalSource is Rectangle)
            {
                isMove_Rect = false;
                rect.ReleaseMouseCapture();
            }

            if (e.OriginalSource is Ellipse)
            {
                isMove_Ell = false;
                ell.ReleaseMouseCapture();
            }
            */
            //释放资源
            var e1 = e.OriginalSource as UIElement;
            if (e1 == null)
                return;
            isMove = false;
            e1.ReleaseMouseCapture();
        }
    }
}