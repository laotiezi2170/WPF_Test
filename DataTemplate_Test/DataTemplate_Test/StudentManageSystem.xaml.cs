using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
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
using static System.Formats.Asn1.AsnWriter;

namespace DataTemplate_Test
{
    /// <summary>
    /// StudentManageSystem.xaml 的交互逻辑
    /// </summary>
    public partial class StudentManageSystem : Window
    {
        public StudentView studentView {  get; set; } = new StudentView();

        public StudentManageSystem()
        {
            InitializeComponent();
            studentView.Add(new StudentModel(80, "杨鹏"));
            studentView.Add(new StudentModel(79, "王为"));
            DataContext = studentView;
            stuList.ItemsSource = studentView.Students;
        }

        private void stuList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //if (stuList == null)
            //    return;
            ////清空
            //if(stuList.SelectedIndex == -1)
            //{
            //    nameText.Text = "";
            //    scoreText.Text = "";
            //    gradeText.Text = "";
            //    apprText.Text = "";
            //}
            //else
            //{
            //    nameText.Text = studentView.Students[stuList.SelectedIndex].Name.ToString();
            //    scoreText.Text = studentView.Students[stuList.SelectedIndex].Score.ToString();
            //    gradeText.Text = studentView.Students[stuList.SelectedIndex].Grade.ToString();
            //    apprText.Text = studentView.Students[stuList.SelectedIndex].Appr.ToString();
            //}


        }

        private void addBtn_Click(object sender, RoutedEventArgs e)
        {
            if (nameInputText.Text == null || scoreInputText.Text == null)
                return;

            //新增列
            studentView.Add(new StudentModel(Convert.ToInt32( scoreInputText.Text),nameInputText.Text));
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

    public static class ScoreGrade
    {
        public static GradeEnum GetGrade(int score)
        {
            int value = score / 20;

            if(value > (int)GradeEnum.A)
            {
                return GradeEnum.F;
            }
            return (GradeEnum)value;

        }

        public static ApprEnum GetAppr(int score)
        {
            int value = score / 20;

            if (value > (int)ApprEnum.满分)
            {
                return ApprEnum.非常差;
            }
            return (ApprEnum)value;

        }
    }

    //分数枚举
    public enum GradeEnum
    {
        F = 0,
        E = 1,
        D= 2,
        C= 3,
        B= 4,
        A= 5,
    }

    public enum ApprEnum
    {
        非常差=0,
        较差 = 1,
        未及格 = 2,
        良好 = 3,
        优秀 = 4,
        满分 =5,
    }

    //数据类
    public class StudentModel:INotifyPropertyChanged
    {
        public StudentModel(int score,string name)
        {
            Score = score;
            Name = name;
            Grade = ScoreGrade.GetGrade(score);
            Appr = ScoreGrade.GetAppr(score);
        }

        private int _score;
        private string _name;
        private GradeEnum _grade;
        private ApprEnum _appr;

        public int Score
        {
            get => _score;
            set
            {
                _score = value;
                OnPropertyChanged();
            }
        }

        public string Name
        {
            get => _name;
            set
            {
                _name = value;
                OnPropertyChanged();
            }
        }

        public GradeEnum Grade
        {
            get => _grade;
            set
            {
                _grade = value;
                OnPropertyChanged();
            }
        }

        public ApprEnum Appr
        {
            get => _appr;
            set
            {
                _appr = value;
                OnPropertyChanged();
            }
        }

        public static void SetGradeAndAppr(StudentModel s1)
        {
            s1.Grade = ScoreGrade.GetGrade(s1.Score);
            s1.Appr = ScoreGrade.GetAppr(s1.Score);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public virtual void OnPropertyChanged([CallerMemberName] string name = null)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged.Invoke(this, new PropertyChangedEventArgs(name));
            }
        }
    }

    //视图类
    public class StudentView
    {
        //数据模型
        public ObservableCollection<StudentModel> Students { get; set; } = new ObservableCollection<StudentModel>();

        //添加数据
        public void Add(StudentModel s1)
        {
            if(s1 != null)
                Students.Add(s1);
        }

        //移除数据
        public void Remove(int index)
        {
            if(index != -1)
            {
                Students.RemoveAt(index);
            }
        }

        //修改数据
        public void ChangeSocre(int index, int value)
        {
            if (index == -1 || value > 100)
                return;
            Students.ElementAt(index).Score += value;
            StudentModel.SetGradeAndAppr(Students.ElementAt(index));
        }
    }

    public class ScoreConvert : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if ((int)value < 60)
                return false;
            return true;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
