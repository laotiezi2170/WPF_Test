using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Globalization;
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
using System.IO;

namespace ICommand_Test
{
    /// <summary>
    /// EditTextWindows.xaml 的交互逻辑
    /// </summary>
    public partial class EditTextWindows : Window
    {
        public int TextNum { get; set; } = 0;
        public  MyFileDialog fileDialog = new MyFileDialog();
        public bool ChangeState = false;
        public bool SaveState = false;

        public EditTextWindows()
        {
            InitializeComponent();
            DataContext = this;
        }

        private void text_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender == null)
                return;
            textB1.Text = $"总字数：{text.Text.Length}" ;
            textB2.Text = $"总行数：{text.LineCount}";
            ChangeState = true;
        }

        private void text_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if (sender == null)
                return;
            textB3.Text = $"选中字符个数：{text.SelectionLength}";
            textB4.Text = $"行位置：{text.GetLineIndexFromCharacterIndex(text.CaretIndex) + 1}";
        }

        private void Open_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = true;
        }

        //打开文本框
        private void Open_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            
            bool? openState = fileDialog.MyOpenFileDialog.ShowDialog();
            if (openState == true)
            {
                this.Title = $"文本编辑器--{fileDialog.MyOpenFileDialog.FileName}";
                string path = fileDialog.MyOpenFileDialog.FileName;
                string context =  File.ReadAllText(path);
                text.Text = context;
            }
        }

        private void New_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            if(string.IsNullOrEmpty(text.Text))
                e.CanExecute = false;
            else
                e.CanExecute = true;

        }

        //新建文本
        private void New_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            if (ChangeState)
            {
                var res =  MessageBox.Show("文件已经被修改，是否要保存文件", "提示", MessageBoxButton.YesNo, MessageBoxImage.Information);
                if (res == MessageBoxResult.Yes)
                {
                    bool? state = fileDialog.MySaveFileDialog.ShowDialog();
                    if (state == true)
                    {
                        string path = fileDialog.MySaveFileDialog.FileName;
                        File.WriteAllText(path, text.Text);
                        MessageBox.Show(this, "保存成功！！！", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }

            }
            text.Text = string.Empty ;
            ChangeState = false ;
        }

        private void Save_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            if(string.IsNullOrEmpty(fileDialog.MyOpenFileDialog.FileName))
            {
                e.CanExecute = false;
            }
            else
            {
                e.CanExecute = true;
            }
        }

        //保存文件
        private void Save_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            string path = fileDialog.MyOpenFileDialog.FileName;
            File.WriteAllText(path, text.Text);
            MessageBox.Show(this,"保存成功！", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void SaveAs_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            if(string.IsNullOrEmpty(text.Text))
                e.CanExecute=false;
            else
                e.CanExecute = true;
        }

        //另存为文件
        private void SaveAs_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            bool? state =  fileDialog.MySaveFileDialog.ShowDialog();
            if(state == true)
            {
                string path = fileDialog.MySaveFileDialog.FileName;
                File.WriteAllText (path, text.Text);
                MessageBox.Show(this,"保存成功！！！","提示",MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }


        private void Close_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = true;
        }

        //关闭窗口
        private void Close_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            if (ChangeState)
            {
                var res = MessageBox.Show("文件已经被修改，是否要保存文件", "提示", MessageBoxButton.YesNo, MessageBoxImage.Information);
                if (res == MessageBoxResult.Yes)
                {
                    bool? state = fileDialog.MySaveFileDialog.ShowDialog();
                    if (state == true)
                    {
                        string path = fileDialog.MySaveFileDialog.FileName;
                        File.WriteAllText(path, text.Text);
                        MessageBox.Show(this, "保存成功！！！", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }

            }
            this.Close();
        }
    }

    //状态栏转换器
    public class StateBarTextNumConvert:IValueConverter
    {
        //总字数转换器
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string str = "0";
            switch((string)parameter)
            {
                case "0":
                    str = $"总字数：{(int)value}";
                    break;

                case "1":
                    str = $"总行数：{(int)value}";
                    break;
            }

            return str;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }

        
    }


    //
    public class MyFileDialog
    {
        //打开文件弹窗
        public OpenFileDialog MyOpenFileDialog = new OpenFileDialog
        {
            Title = "选择打开的文件",
            Filter = "文本文件|*.txt",
            Multiselect = false
        };

        //保存文件弹窗
        public SaveFileDialog MySaveFileDialog = new SaveFileDialog
        {
            Title = "保存文件",
            Filter = "文本文件|*.txt",
            DefaultExt = ".txt",
            FileName = "新建文档",
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
            AddExtension = true,
            OverwritePrompt = true,
            ValidateNames = true
        };

        
    }
}
