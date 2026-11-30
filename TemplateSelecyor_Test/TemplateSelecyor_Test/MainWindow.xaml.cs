using System.Security.Cryptography.X509Certificates;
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

namespace TemplateSelecyor_Test
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        internal View view {  get; set; } = new View();
        public string[] strings = { "班级列表", "教师列表", "学生列表" };
        public MainWindow()
        {
            InitializeComponent();
            
            for(int i = 0; i < strings.Length; i++)
            {
                selectBox.Items.Add(strings[i]);
            }
            selectBox.SelectedIndex = 0;
            displayList.ItemsSource = view.ClassView;
        }

        private void selectBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (selectBox == null)
                return;

            switch(selectBox.SelectedIndex)
            {
                case 0:
                    displayList.ItemsSource = view.ClassView;
                    break;

                case 1:
                    displayList.ItemsSource = view.TeaView;
                    break;
                case 2:
                    displayList.ItemsSource = view.StuView;
                    break;

                default:
                    displayList.ItemsSource = view.ClassView;
                    break;
            }
        }
    }
}