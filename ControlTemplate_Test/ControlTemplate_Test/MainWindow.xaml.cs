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

namespace ControlTemplate_Test
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public ObservableCollection<Student> students { get; set; } = new ObservableCollection<Student>();
        public MainWindow()
        {
            InitializeComponent();
            students.Add(new Student("杨鹏","01"));
            students.Add(new Student("王五", "02"));
            students.Add(new Student("李欣", "03")); 
            students.Add(new Student("钟离田", "04"));
            students.Add(new Student("钟离田", "04"));
            students.Add(new Student("钟离田", "04"));

            DataContext = this;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("按钮被点击");
        }
    }


    //学生类
    public class Student : INotifyPropertyChanged
    {
        private string _name = "";
        private string _id ="";

        public string Name 
        { 
            get => _name;
             set
            {
                _name = value;
                OnPropertyChanged();
            }
        }

        public string ID
        {
            get => _id;
            set
            {
                _id = value;
                OnPropertyChanged();
            }
        }

        public Student(string name, string id)
        {
            Name = name;
            _id = id;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public void OnPropertyChanged([CallerMemberName]string propertyName = null)
        {
            if(PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }

}