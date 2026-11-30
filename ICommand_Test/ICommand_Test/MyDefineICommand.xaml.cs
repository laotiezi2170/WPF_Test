using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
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
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Xml.Linq;

namespace ICommand_Test
{
    /// <summary>
    /// MyDefineICommand.xaml 的交互逻辑
    /// </summary>
    public partial class MyDefineICommand : Window
    {

        public UserViewModel user { get; set; } = new UserViewModel();

        public MyDefineICommand()
        {
            InitializeComponent();
            DataContext = this;
            //添加权限
            for(int i = 0; i < AccessList.AccessArr.Length; i++)
            {
                combo1.Items.Add(AccessList.AccessArr[i]);
            }

            //添加用户
            
        }

        private void nameBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            UserViewModel.Name = nameBox.Text;
        }

        private void idBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            UserViewModel.ID = idBox.Text;
        }

        private void combo1_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UserViewModel.Access = combo1.SelectedItem.ToString() ?? AccessList.GetAccess(AccessType.生产);
        }
    }

    //自定义的通用命令
    public class MyCommand : ICommand
    {

        public Action<object> _execute;
        public Func<object, bool> _canExecute;

        //传递委托命令
        public MyCommand(Action<object> execute,Func<object, bool> canExecute)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter)
        {
            return _canExecute(parameter );
        }

        public void Execute(object? parameter)
        {
            _execute(parameter);
        }

        //自动触发状态改变事件
        public event EventHandler? CanExecuteChanged
        {
            add
            {
                CommandManager.RequerySuggested += value;
            }

            remove
            {
                CommandManager.RequerySuggested -= value;
            }
        }

        //手动触发
        public void MyRaiseCanExecuteChanged()
        {
            CommandManager.InvalidateRequerySuggested();
        }


    }



    public enum AccessType
    {
        生产 = 0,
        ME,
        工艺,
        供应商,
        管理员
    }

    //权限名单
    public static class AccessList
    {
        //权限名单
        public static readonly string[] AccessArr = { "生产", "ME", "工艺", "供应商", "管理员" };



        public static string GetAccess(AccessType type)
        {
            return AccessArr[(int)type];
        }
    }

    //数据类
    public class User:INotifyPropertyChanged
    {
        private string _name;
        private string _id;
        private string _access;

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

        public string Access
        {
            get => _access;
            set
            {
                _access = value;
                OnPropertyChanged();
            }
        }

        public User(string name, string id,string access) 
        {
            Name = name;
            ID = id;
            Access = access;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged([CallerMemberName]string name = null)
        {
            if(PropertyChanged != null)
                PropertyChanged.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

    //表格
    public class UserViewModel
    {
        public static string Name = "默认名字";
        public static string ID = "默认ID";
        public static string Access = AccessList.GetAccess(AccessType.生产);
        //数据源
        public ObservableCollection<User> UserItems { get; set; } = new ObservableCollection<User> { };

        //命令
        public ICommand AddCmd { get; set; }
        public ICommand DelCmd { get; set; }
        public ICommand ClearCmd { get; set; }

        public UserViewModel()
        {
            AddCmd = new MyCommand(execute:_ => AddItem(),canExecute:_ => true);
            DelCmd = new MyCommand(execute: param => DelItem(Convert.ToInt32(param)), canExecute: param => Convert.ToInt32(param) == -1 ? false:true);
            ClearCmd = new MyCommand(execute: _ => ClearItem(), canExecute: _ => UserItems.Count == 0 ? false : true);
        }

        //添加数据源
        public void AddItem()
        {
            //string name;
            //string id;
            //string access;

            UserItems.Add(new User(Name,ID,Access));
        }

        //删除数据源
        public void DelItem(int index)
        {
            UserItems.RemoveAt(index);
        }

        public void ClearItem()
        {
            UserItems.Clear();
        }
    }


}
