using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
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

namespace DataTemplate_Test
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public ObservableCollection<Student> stu { get; set; } = new ObservableCollection<Student>();

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            list1.ItemsSource = stu;
            SetModel();
        }

        //初始化stu
        public void SetModel()
        {
            stu.Add(new Student() { Name="杨鹏",ID = "123",Grade="大学一年级" });
            stu.Add(new Student() { Name = "小王", ID = "12345", Grade = "大学三年级" });
            stu.Add(new Student() { Name = "小李", ID = "45678", Grade = "大学二年级" });
        }
    }

    //数据类
    public class Student : INotifyPropertyChanged
    {

        private string _id;
        private string _name;
        private string _grade;

        public string ID
        {
            get => _id;
            set
            {
                _id = value;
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

        public string Grade
        {
            get => _grade;
            set
            {
                _grade = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public virtual void OnPropertyChanged([CallerMemberName]string name = null)
        {
            if(PropertyChanged != null)
            {
                PropertyChanged.Invoke(this, new PropertyChangedEventArgs(name));
            }
        }
    }


}