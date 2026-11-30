using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace HierarchicalDataTemplate_Test
{
    //年级枚举
    public enum GradeEnum
    {
        None = 0,
        七年级 = 1,
        八年级,
        九年级
    }

    //班级枚举
    public enum ClassEnum
    {
        None = 0,
        一班 = 1,
        二班,
        三班
    }


    //教师学科枚举
    public enum SubjectEnum
    {
        None=0,
        语文,
        数学,
        英语
    }

    public class MyClassModel
    {
        //教师
        private ObservableCollection<Teacher> _teachers = new ObservableCollection<Teacher>();

        //学生
        private ObservableCollection<Student> _students = new ObservableCollection<Student>();

        //班级
        private ObservableCollection<MyClass> _classes = new ObservableCollection<MyClass>();

        private string _infor;

        public string Infor
        {
            get => _infor;
            set => _infor = value;
        }

        public ObservableCollection<Teacher> Teachers
        {
            get => _teachers;
            set
            {
                _teachers = value;
                //OnPropertyChanged();
            }
        }

        public ObservableCollection<Student> Students
        {
            get => _students;
            set
            {
                _students = value;
                //OnPropertyChanged();
            }
        }

        public ObservableCollection<MyClass>  MyClasses
        {
            get => _classes;
            set
            {
                _classes = value;
                //OnPropertyChanged();
            }
        }

        public void AddStudent(Student student)
        {
            Students.Add(student);
        }

        public void AddTeacher(Teacher teacher)
        {
            Teachers.Add(teacher);
        }

        public void AddClass(MyClass myclass)
        {
            MyClasses.Add(myclass);
        }
    }


    public class MyClass : INotifyPropertyChanged
    {
        public MyClass(GradeEnum grade, ClassEnum classvar)
        {
            MyClassVar = classvar;
            MyGrade = grade;
        }


        //年级
        private GradeEnum _myGrade;

        //班级
        private ClassEnum _myClassVar;

        

        public GradeEnum MyGrade
        {
            get => _myGrade;
            set
            {
                _myGrade = value;
                OnPropertyChanged();
            }
        }

        public ClassEnum  MyClassVar
        {
            get => _myClassVar;
            set
            {
                _myClassVar = value;
                OnPropertyChanged();
            }
        }

        

        public event PropertyChangedEventHandler? PropertyChanged;

        public void OnPropertyChanged([CallerMemberName]string name=null)
        {
            if(PropertyChanged != null)
                PropertyChanged.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

    public class Teacher
    {
        public Teacher(string name, SubjectEnum subjectEnum)
        {
            Name = name;
            Subject = subjectEnum;
        }

        //名字
        private string _name ;

        //学科
        private SubjectEnum _subject;

        public string Name
        {
            get => _name;
            set
            {
                _name = value;
                OnPropertyChanged();
            }
        }

        public SubjectEnum Subject 
        {
            get => _subject;
            set
            {
                _subject = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public void OnPropertyChanged([CallerMemberName] string name = null)
        {
            if (PropertyChanged != null)
                PropertyChanged.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

    public class Student
    {
        public Student(string name,string id)
        {
            Name = name;
            ID = id;
        }

        //名字
        private string  _name;

        //id
        private string  _id;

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

        public event PropertyChangedEventHandler? PropertyChanged;

        public void OnPropertyChanged([CallerMemberName] string name = null)
        {
            if (PropertyChanged != null)
                PropertyChanged.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

    public class ClassNode
    {
        public string Title { get; set; }

        public ObservableCollection<GroupNode> Children { get; set; } = new ObservableCollection<GroupNode>();
    }

    public class GroupNode
    {
        public string Title { get; set; }

        public ObservableCollection<object> Children { get; set; } = new ObservableCollection<object>();
    }

}
