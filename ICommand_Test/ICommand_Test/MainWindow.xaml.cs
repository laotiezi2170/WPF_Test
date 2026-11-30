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

namespace ICommand_Test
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

        private void CommandBinding_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            if(text1 != null && text1.Text == "STOP")
                e.CanExecute = false;
            else
                e.CanExecute = true;
        }

        private void CommandBinding_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            text1.Text = string.Empty;
        }

        private void CommandBinding_CanExecute_1(object sender, CanExecuteRoutedEventArgs e)
        {
            
            if (text1 != null && text1.SelectedText == string.Empty)
                e.CanExecute = false;
            else
                e.CanExecute = true;
        }

        private void CommandBinding_Executed_1(object sender, ExecutedRoutedEventArgs e)
        {

        }

        private void CommandBinding_CanExecute_MyRoutedUICommand_Clear(object sender, CanExecuteRoutedEventArgs e)
        {
            if (text2 != null && text2.Text == "STOP")
                e.CanExecute = false;
            else
                e.CanExecute = true;
        }

        private void CommandBinding_Executed_MyRoutedUICommand_Clear(object sender, ExecutedRoutedEventArgs e)
        {
            text2.Text = string.Empty;
        }
    }


    #region 自定义的路由命令
    public class MyRoutedUICommand
    {
        public static readonly RoutedUICommand Clear = new RoutedUICommand(
            text:"清空文本",
            name:"清空命令",
            ownerType: typeof(MyRoutedUICommand),
            inputGestures: new InputGestureCollection  // 默认快捷键
                {
                    new KeyGesture(Key.L, ModifierKeys.Control)
                });
    }


    #endregion
}