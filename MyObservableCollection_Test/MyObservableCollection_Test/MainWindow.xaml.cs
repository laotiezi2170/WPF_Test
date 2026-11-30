using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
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

namespace MyObservableCollection_Test
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MyCollection p1 { get; set; } = new MyCollection();
        public MyMultiValueConverter myMultiValueConverter = new MyMultiValueConverter();
        public NullTest nullTest { get; set; }
        public CollectionViewSource collview;
        public CollectionViewSource collview1;
        public CollectionViewSource collview2;
        public CollectionViewSource collview3;
        public CollectionViewSource collview4;
        public MainWindow()
        {
            InitializeComponent();

            //将自己传入数据上下文
            DataContext = this;

            //创建集合视图源
            collview = new CollectionViewSource() { Source=p1.people};
            //添加排序规则
            collview.SortDescriptions.Add( new SortDescription("Age", ListSortDirection.Descending));
            //将视图添加到listbox中
            box2.ItemsSource = collview.View;

            //创建集合视图源
            collview1 = new CollectionViewSource() { Source = p1.people };
            //添加过滤委托
            collview1.Filter += collview_Filter;
            //将视图添加到listbox中
            box3.ItemsSource = collview1.View;

            //创建集合视图源
            collview2 = new CollectionViewSource() { Source = p1.people };
            //添加分组
            collview2.GroupDescriptions.Add(new PropertyGroupDescription("Sex"));
            //将视图添加到listbox中
            box4.ItemsSource = collview2.View;

            //创建集合视图
            collview3 = new CollectionViewSource() { Source = p1.people };
            
            //将视图添加到listbox中
            box5.ItemsSource = collview3.View;
            box6.ItemsSource = collview3.View;

        }

        

        private void btu1_Click(object sender, RoutedEventArgs e)
        {
            p1.people[0].MyName = "123456";

            switch (box1.Text)
            {
                case "1":
                    p1.people.Add(new Person() { MyName = "王鹏", Age = 23, Id = 5234 });
                    break;

                case "2":
                    p1.people.RemoveAt(0);
                    break;

                case "3":
                    p1.people.Move(0, 1);
                    break;

                case "4":
                    p1.people.Insert(1, new Person() { MyName = "李鹏", Age = 12, Id = 3412 });
                    break;

                case "5":
                    p1.people.Clear();
                    break;
            }

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            collview3.View.MoveCurrentToNext();
        }


        //过滤的委托函数
        private void collview_Filter(object sender, FilterEventArgs e)
        {
            if (e.Item is Person person)
            {
                if (person.Age > 19)
                {
                    e.Accepted = false;
                }
            }
        }
    }

    //集合需要的数据
    public class Person:INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        public string? myname;

        public string? MyName 
        { 
            set 
            {
                myname = value;
                OnPropertyChanged(); 
            }
            get => myname; 
        }
        public int Age { set; get; }
        public int Id { set; get; }
        public string Sex { set; get; } = "男";

        private void OnPropertyChanged([CallerMemberName]string name = null)
        {
            if(PropertyChanged != null)
            {
                PropertyChanged.Invoke(this, new PropertyChangedEventArgs(name));
            }
        }
    }

    //集合显示  
    public class MyCollection
    {
        public ObservableCollection<Person> people { get; } = new ObservableCollection<Person>();

        public MyCollection()
        {
            people.Add(new Person() { MyName = "杨鹏", Age = 18, Id = 1234, Sex = "男" });
            people.Add(new Person() { MyName = "陈鹏", Age = 20, Id = 2319, Sex = "男" });
            people.Add(new Person() { MyName = "小李", Age = 20, Id = 2319, Sex = "女" });
        }
    }


    //多值转换器
    public class MyMultiValueConverter : IMultiValueConverter
    {
        object IMultiValueConverter.Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            //如果为空就返回null
            if (values == null || values.Length < 2)
                return (double)1;

            try
            {
                double a = (Convert.ToDouble(values[0]) * Convert.ToDouble(values[1]));
                return a;
            }
            catch
            {
                return (double)1;
            }
            
            //将数值相乘返回
            
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    //测试空的类
    public class NullTest
    {
        public List<Person> n1 { get; set; }
    }



}