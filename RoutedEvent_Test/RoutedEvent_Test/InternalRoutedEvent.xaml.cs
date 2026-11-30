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

namespace RoutedEvent_Test
{
    /// <summary>
    /// InternalRoutedEvent.xaml 的交互逻辑
    /// </summary>
    public partial class InternalRoutedEvent : Window
    {

        public bool IsCap = false;

        public bool IsDrag = false;

        public InternalRoutedEvent()
        {
            InitializeComponent();
            this.DataContext = this;
        }

        #region 鼠标的事件

        private void Button_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            text1.Text += "鼠标左键按下\n";
            
            

        }

        private void Button_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            text1.Text += "鼠标左键松开\n";
            if (IsCap)
            {
                //释放鼠标
                but1.ReleaseMouseCapture();
                IsCap = false;
                text1.Text += "鼠标被释放\n";
            }
            
        }

        private void Button_PreviewMouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            text1.Text += "鼠标右键按下\n";
            
        }

        private void Button_PreviewMouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            text1.Text += "鼠标右键松开\n";
            if (!IsCap)
            {

                //捕获鼠标
                but1.CaptureMouse();
                IsCap = true;
                text1.Text += "鼠标被捕获\n";
            }
        }

        private void but1_MouseMove(object sender, MouseEventArgs e)
        {
            Point p;
            if (IsCap)
            {
                
                p =  e.GetPosition(w1);
                text3.Text = $"({p.X},{p.Y})";
                //text4.Text = Y.ToString();
                
            }
        }

        private void Button_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            //text1.Text += "任一鼠标被按下\n";
        }

        private void Button_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            //text1.Text += "任一鼠标被松开\n";
        }

        private void Button_MouseWheel(object sender, MouseWheelEventArgs e)
        {
            //text1.Text += "鼠标滚轮滚动\n";
        }

        private void Button_MouseEnter(object sender, MouseEventArgs e)
        {
            //text1.Text += "鼠标进去\n";
        }

        private void Button_MouseLeave(object sender, MouseEventArgs e)
        {
            //text1.Text += "鼠标离开\n";
        }

        private void but2_Click(object sender, RoutedEventArgs e)
        {
            text2.Text += "按钮被点击\n";
        }



        #endregion

        #region 鼠标拖拽的事件
        //拖拽的判断
        private void but3_MouseMove(object sender, MouseEventArgs e)
        {
            if(!IsDrag)
            {
                if(e.LeftButton == MouseButtonState.Pressed)
                {
                    string data = but3.Content.ToString();
                    DataObject dataObject = new DataObject(DataFormats.Text, data);
                    DragDrop.DoDragDrop(but3, dataObject, DragDropEffects.Copy);
                    IsDrag = true;
                }
            }
            else
                if(e.LeftButton != MouseButtonState.Pressed)
                {
                    IsDrag = false;
                }
            e.Handled = true;
        }

        //只要还在拖动就一直进入判断光标
        private void but3_GiveFeedback(object sender, GiveFeedbackEventArgs e)
        {
            if(e.Effects == DragDropEffects.Copy)
            {
                Mouse.SetCursor(Cursors.Cross);
            }
            else
            {
                Mouse.SetCursor(Cursors.No);
            }
            e.Handled = true;
                
        }



        //进入拖动目标区域
        private void text4_PreviewDragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.Text))
            {
                e.Effects = DragDropEffects.Copy;
            }
            else
            {
                e.Effects = DragDropEffects.None;
            }
            e.Handled = true;
        }

        //目标区域拖动
        private void text4_PreviewDragOver(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.Text))
            {
                e.Effects = DragDropEffects.Copy;
            }
            else
            {
                e.Effects = DragDropEffects.None;
            }
            e.Handled = true;
        }

        //松开释放的事件
        private void text4_PreviewDrop(object sender, DragEventArgs e)
        {
            if(IsDrag)
            if(e.Data.GetDataPresent(DataFormats.Text))
            {
                string str = (string)e.Data.GetData(DataFormats.Text);
                text4.Text += str;
            }
            e.Handled = true;
        }


        #endregion

        #region 键盘的事件

        private void text5_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            //text5.Text += $"{e.Key}被按下\n";

            bool sysState =  e.KeyboardDevice.IsKeyDown(Key.LeftCtrl) || e.KeyboardDevice.IsKeyDown(Key.RightCtrl);
            if(sysState && e.KeyboardDevice.IsKeyDown(Key.S))
            {
                text5.Text += $"ctrl+s被触发\n";
            }
        }

        private void text5_PreviewKeyUp(object sender, KeyEventArgs e)
        {
            //text5.Text += $"{e.Key}被松开\n";
        }

        private void but4_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            //text5.Text += $"文本内容是{e.Text}\n";
        }
        #endregion

        #region 生命周期事件
        //可能特殊的使用的方法 不能这样直接写
        private void but5_Initialized(object sender, EventArgs e)
        {
            text6.Text += "按键初始化完毕\n";
        }

        private void but5_Loaded(object sender, RoutedEventArgs e)
        {
            text6.Text += "按键渲染加载完毕\n";
            stack.Children.Remove(but5);
        }

        private void but5_Unloaded(object sender, RoutedEventArgs e)
        {
            text6.Text += "按键被系统释放";
        }
        #endregion
    }
}
