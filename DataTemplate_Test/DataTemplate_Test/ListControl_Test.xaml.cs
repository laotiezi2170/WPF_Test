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

namespace DataTemplate_Test
{
    /// <summary>
    /// ListControl_Test.xaml 的交互逻辑
    /// </summary>
    public partial class ListControl_Test : Window
    {
        public StudentView studentView { get; set; } = new StudentView();
        public ListControl_Test()
        {
            InitializeComponent();
            studentView.Add(new StudentModel(80, "杨鹏"));
            studentView.Add(new StudentModel(79, "王为"));
            DataContext = studentView;
            stuList.ItemsSource = studentView.Students;
        }

        private void addBtn_Click(object sender, RoutedEventArgs e)
        {
            if (nameInputText.Text == null || scoreInputText.Text == null)
                return;

            //新增列
            studentView.Add(new StudentModel(Convert.ToInt32(scoreInputText.Text), nameInputText.Text));
        }

        private void delBtn_Click(object sender, RoutedEventArgs e)
        {
            if (stuList.SelectedIndex == -1)
                return;

            //删除列
            studentView.Remove(stuList.SelectedIndex);
        }

        private void incrScoreBtn_Click(object sender, RoutedEventArgs e)
        {
            if (stuList.SelectedIndex == -1)
                return;


            studentView.ChangeSocre(stuList.SelectedIndex, 2);
        }

        private void decrScoreBtn_Click(object sender, RoutedEventArgs e)
        {
            if (stuList.SelectedIndex == -1)
                return;


            studentView.ChangeSocre(stuList.SelectedIndex, -2);
        }
    }
}
