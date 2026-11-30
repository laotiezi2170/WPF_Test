using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Configuration;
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

namespace Binding_Test
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public Student Stu;
        public Company company;

        public string mystring { set; get; } = "234567890";

        public MyCollection p1 = new MyCollection();

        public MainWindow()
        {
            InitializeComponent();



            //初始化binding
            Binding binding = new Binding();
            Stu = new Student();

            //bind的源对象和属性赋值
            binding.Source = Stu;
            binding.Path = new PropertyPath("Name");
            //建立绑定
            BindingOperations.SetBinding(this.box,TextBox.TextProperty,binding);



            //初始化列表集合
            company = new Company() { Name = "杨鹏的公司",Depart = new List<Depaetment>()};
            
            Depaetment d1 = new Depaetment() { Posts= new List<Post>() { new Post() { Name = "文员"}, new Post() { Name = "人事" } },Name = "人事部门" };
            Depaetment d2 = new Depaetment() { Posts = new List<Post>() { new Post() { Name = "技术员" }, new Post() { Name = "工程师" } }, Name = "技术部门" };
            company.Depart.Add(d1);
            company.Depart.Add(d2);

            box5.SetBinding(TextBox.TextProperty,new Binding("Depart[0].Name") { Source = company });

            //空绑定
            box6.SetBinding(TextBox.TextProperty, new Binding("."){ Source = mystring });

            //初始化集合
            this.DataContext = this.p1;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Stu.Name += "Name";
            mystring += "str";
            //box6.SetBinding(TextBox.TextProperty, new Binding(".") { Source = mystring });
        }
    }


    //继承该接口
    public class Student: INotifyPropertyChanged
    {
        //声明时间 名字必须是这个
        public event PropertyChangedEventHandler PropertyChanged;
        
        private string name = "";

        public string Name
        {
            set
            {
                name = value;
                //调用该函数来通知
                if(PropertyChanged != null)
                {
                    OnPropertyChanged();
                }
            }

            get
            {
                return name;
            }
        }

        //通过特性实现名字的传入 无需显示传递了 系统自动检测调用放的名字
        protected virtual void OnPropertyChanged([CallerMemberName]string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

    }

    //公司
    public class Company
    {
        private string? name;

        public string Name
        {
            set
            {
                name = value;
            }

            get
            {
                return name;
            }
        }

        public List<Depaetment> Depart { set; get; }
    }

    //部门
    public class Depaetment
    {
        private string? name;

        public string Name
        {
            set
            {
                name = value;
            }

            get
            {
                return name;
            }
        }

        public List<Post> Posts { set; get; }
    }

    //职位
    public class Post
    {
        private string? name;

        public string Name
        {
            set
            {
                name = value;
            }

            get
            {
                return name;
            }
        }
    }

    public class Person
    {
        public string? MyName { set; get; } 
        public int Age { set; get; }
        public int Id { set; get; }
    }


    //集合试图
    public class MyCollection
    {
        public ObservableCollection<Person> people { get; } = new ObservableCollection<Person>();

        public MyCollection()
        {
            people.Add(new Person() { MyName = "杨鹏", Age = 18 ,Id = 1234}) ;
            people.Add(new Person() { MyName = "陈鹏", Age = 20, Id = 2319 });
        }
    }



}