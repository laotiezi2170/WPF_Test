using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HierarchicalDataTemplate_Test
{
    public class View
    {
        
        public ObservableCollection<MyClassModel> ClassView { get; set; } = new ObservableCollection<MyClassModel>();

        public ObservableCollection<ClassNode> ClassNodes { get; set; } = new ObservableCollection<ClassNode>();

        public View()
        {
            int num = 3;
            //手动添加完数据
            for(int i = 0; i < num; i++)
            {
                ClassView.Add(new MyClassModel());
                switch (i)
                {
                    case 0:
                        ClassView.ElementAt(i).AddTeacher(new Teacher("李小", SubjectEnum.语文));
                        ClassView.ElementAt(i).AddTeacher(new Teacher("王好", SubjectEnum.数学));
                        ClassView.ElementAt(i).AddTeacher(new Teacher("欧阳静静", SubjectEnum.英语));

                        ClassView.ElementAt(i).AddStudent(new Student("杨鹏", "01"));
                        ClassView.ElementAt(i).AddStudent(new Student("陈皮", "02"));
                        ClassView.ElementAt(i).AddStudent(new Student("郝精", "03"));

                        ClassView.ElementAt(i).AddClass(new MyClass(GradeEnum.七年级, ClassEnum.一班));

                        ClassView.ElementAt(i).Infor = "七年级一班信息";
                        break;

                    case 1:
                        ClassView.ElementAt(i).AddTeacher(new Teacher("王菲", SubjectEnum.语文));
                        ClassView.ElementAt(i).AddTeacher(new Teacher("杨欧", SubjectEnum.数学));
                        ClassView.ElementAt(i).AddTeacher(new Teacher("李超", SubjectEnum.英语));

                        ClassView.ElementAt(i).AddStudent(new Student("李陈", "01"));
                        ClassView.ElementAt(i).AddStudent(new Student("王雯雯", "02"));
                        ClassView.ElementAt(i).AddStudent(new Student("郝勇", "03"));

                        ClassView.ElementAt(i).AddClass(new MyClass(GradeEnum.八年级, ClassEnum.一班));
                        ClassView.ElementAt(i).Infor = "八年级一班信息";
                        break;

                    case 2:
                        ClassView.ElementAt(i).AddTeacher(new Teacher("小陈", SubjectEnum.语文));
                        ClassView.ElementAt(i).AddTeacher(new Teacher("梅冬", SubjectEnum.数学));
                        ClassView.ElementAt(i).AddTeacher(new Teacher("欧阳东方", SubjectEnum.英语));

                        ClassView.ElementAt(i).AddStudent(new Student("王李", "01"));
                        ClassView.ElementAt(i).AddStudent(new Student("周沟", "02"));
                        ClassView.ElementAt(i).AddStudent(new Student("郝你", "03"));

                        ClassView.ElementAt(i).AddClass(new MyClass(GradeEnum.九年级, ClassEnum.一班));
                        ClassView.ElementAt(i).Infor = "九年级一班信息";
                        break;
                }
            }

            foreach(var classView in ClassView)
            {
                string title = classView.Infor;
                ClassNode classNode = new ClassNode { Title = title };

                GroupNode classGNode = new GroupNode();
                classGNode.Title = "班级信息";
                foreach (MyClass student in classView.MyClasses)
                {
                    classGNode.Children.Add(student);
                }
                classNode.Children.Add(classGNode);

                GroupNode teaGNode = new GroupNode();
                teaGNode.Title = "教师信息";
                foreach (var teacher in classView.Teachers)
                {
                    teaGNode.Children.Add(teacher);
                }
                classNode.Children.Add(teaGNode);

                GroupNode stuGNode = new GroupNode();
                stuGNode.Title = "学生信息";
                foreach (var teacher in classView.Students)
                {
                    stuGNode.Children.Add(teacher);
                }
                classNode.Children.Add(stuGNode);

                ClassNodes.Add(classNode);


            }

        }
    }
}
