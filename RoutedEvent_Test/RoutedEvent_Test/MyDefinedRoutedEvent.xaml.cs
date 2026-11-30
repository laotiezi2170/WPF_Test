using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.RightsManagement;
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
    /// MyDefinedRoutedEvent.xaml 的交互逻辑
    /// </summary>
    public partial class MyDefinedRoutedEvent : Window
    {
        public MyClassEvent myClassEvent { get; set; } = new MyClassEvent();
        public string str { get; set; } = "1234";
        public MyDefinedRoutedEvent()
        {
            InitializeComponent();
            this.DataContext = this;
        }

        private void MyButton_LongPress(object sender, RoutedEventArgs e)
        {
            string str = "";
            if (sender is Button)
            {
                str = "Button";
            }
            else
            if (sender is StackPanel)
            {
                str = "StackPanel";
            }
            else
            if (sender is Grid)
            {
                str = "Grid";
            }
            else
            if (sender is Window)
            {
                str = "Window";
            }

            text1.Text += str + "\n";
            text1.Text += $"ClickEvent Name: {e.RoutedEvent.Name}\n";
            text1.Text += $"RoutingStrategy: {e.RoutedEvent.RoutingStrategy}\n";
            text1.Text += $"HandlerType: {e.RoutedEvent.HandlerType}\n";
            text1.Text += $"OwnerType: {e.RoutedEvent.OwnerType}\n\n";
        }

        private void MyButton_Click(object sender, RoutedEventArgs e)
        {
            text2.Text += "click点击触发\n";
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MyAddEvent.OnMyClick(text3);
        }

        private void TextBlock_MyClick(object sender, RoutedEventArgs e)
        {
            string str = "";
            if (sender is Button)
            {
                str = "Button";
            }
            else
            if (sender is StackPanel)
            {
                str = "StackPanel";
            }
            else
            if (sender is Grid)
            {
                str = "Grid";
            }
            else
            if (sender is Window)
            {
                str = "Window";
            }
            else
            if (sender is TextBlock)
            {
                str = "TextBlock";
            }

            text3.Text += str + "\n";
            text3.Text += $"ClickEvent Name: {e.RoutedEvent.Name}\n";
            text3.Text += $"RoutingStrategy: {e.RoutedEvent.RoutingStrategy}\n";
            text3.Text += $"HandlerType: {e.RoutedEvent.HandlerType}\n";
            text3.Text += $"OwnerType: {e.RoutedEvent.OwnerType}\n\n";
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            text4.Text = "按钮被按下"+MyClassEvent.num.ToString()+"次";
        }

        private void Window_Unloaded(object sender, RoutedEventArgs e)
        {
            //this.Title = "窗口即将被关闭";
           
        }
    }

    //自定义的事件
    public class MyButton : Button
    {
        //路由事件
        public static readonly RoutedEvent LongPressEvent =
            EventManager.RegisterRoutedEvent(
                "LongPress",
                RoutingStrategy.Bubble,
                typeof(RoutedEventHandler),
                typeof(MyButton));

        //CLR包装器
        public event RoutedEventHandler LongPress
        {
            add { AddHandler(LongPressEvent, value); }
            remove { RemoveHandler(LongPressEvent, value); }
        }

        //调用事件的方法
        protected virtual void OnLongPress()
        {
            RoutedEventArgs args = new RoutedEventArgs(LongPressEvent);
            RaiseEvent(args);
        }

        //计算时间间隔
        public Stopwatch PressTime = new Stopwatch();

        public MyButton()
        {
            AddHandler(MouseLeftButtonDownEvent, new MouseButtonEventHandler(MouseLeftDown), true);
            AddHandler(MouseLeftButtonUpEvent, new MouseButtonEventHandler(MouseLeftUp), true);
            //this.MouseLeftButtonDown += MouseLeftDown;
            //this.MouseLeftButtonUp += MouseLeftUp;
        }

        public void MouseLeftUp(object sender, MouseButtonEventArgs e)
        {
            this.PressTime.Stop();
            if (PressTime.Elapsed.TotalMilliseconds >= 2000)
            {
                OnLongPress();
            }
        }

        public void MouseLeftDown(object sender, MouseButtonEventArgs e)
        {
            this.PressTime.Restart();

        }

    }

    //重用现有路由事件
    public class Owner_Test
    {
        //定义路由事件 通过AddOwner复用已有的路由事件
        public static readonly RoutedEvent MyOwnerEvent = Button.ClickEvent.AddOwner(typeof(Owner_Test));
    }

    //附加事件
    public static class  MyAddEvent
    {
        //注册附加事件
        public static readonly RoutedEvent MyClickEvent =
            EventManager.RegisterRoutedEvent(
                "MyClick",
                RoutingStrategy.Bubble,
                typeof(RoutedEventHandler),
                typeof(MyAddEvent));

        //为附加事件添加方法
        public static void AddMyClickHandler(DependencyObject element, RoutedEventHandler handler)
        {
            if (element is UIElement uiElement)
            {
                uiElement.AddHandler(MyClickEvent, handler);
            }
        }

        //为附加事件移除方法
        public static void RemoveMyClickHandler(DependencyObject element, RoutedEventHandler handler)
        {
            if (element is UIElement uiElement)
            {
                uiElement.RemoveHandler(MyClickEvent, handler);
            }
        }

        //触发事件的方法
        public static void OnMyClick(UIElement element)
        {
            element.RaiseEvent(new RoutedEventArgs(MyClickEvent, element));
        }
    }

    //自定义的类处理事件
    public class MyClassEvent
    {
        public static int num = 0;

        //在静态构造函数中 注册类事件
        static MyClassEvent()
        {
            EventManager.RegisterClassHandler(
                typeof(Button),
                Button.ClickEvent,
                new RoutedEventHandler(OnMyClick),
                false
                );

            
        }

        //事件处理程序
        static void OnMyClick(object sender, RoutedEventArgs e)
        {
            num++;
            if (num > 10)
                e.Handled = true;
        }



    }
}
