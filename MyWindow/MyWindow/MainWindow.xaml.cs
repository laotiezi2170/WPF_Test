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

namespace MyWindow
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MyChildWindow myChild { get; set; }

        public MainWindow()
        {
            InitializeComponent();
            


        }

        private void OpenChileWindow_Click(object sender, RoutedEventArgs e)
        {
            if (myChild == null)
            {
                myChild = new MyChildWindow();
                myChild.Owner = this;
            }

            if(myChild.ClosingState == true)
            {
                myChild.ClosingState = false;
                myChild = new MyChildWindow();
                myChild.Owner = this;
            }
            
            if(myChild.IsLoaded == false)
            {
                myChild.Show();
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if(myChild == null)
            {
                myChild = new MyChildWindow();
            }
            myChild.Owner = this;
            myChild.w1 = this;

        }

        private void Window_Activated(object sender, EventArgs e)
        {
            
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            var res =  MessageBox.Show("是否关闭窗口","提示",MessageBoxButton.YesNo);
            if(res == MessageBoxResult.No)
            {
                e.Cancel = true;
            }
        }

        private void CloseWindow_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}