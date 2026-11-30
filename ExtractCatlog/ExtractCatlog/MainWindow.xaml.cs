using Microsoft.Win32;
using System.IO;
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
using PdfiumViewer;

namespace ExtractCatlog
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

        public void LoadPDF(string filepath)
        {
            if(!File.Exists(filepath))
            {
                MessageBox.Show("文件不存在", "提示");
                return;
            }


        }

        private void OpenBut_Click(object sender, RoutedEventArgs e)
        {
            var openDialog = new OpenFileDialog
            {
                Title = "选择PDF文件",
                Filter = "PDF文件 (*.pdf)|*.pdf|所有文件 (*.*)|*.*",
            };

            if(openDialog.ShowDialog() == true)
            {
                LoadPDF(openDialog.FileName);
                
            }
        }
    }
}