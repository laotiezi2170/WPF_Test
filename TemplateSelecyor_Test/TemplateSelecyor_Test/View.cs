using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TemplateSelecyor_Test
{
    internal class View
    {
        public ObservableCollection<Student> StuView { get; set; } = new ObservableCollection<Student>();
        public ObservableCollection<Teacher> TeaView { get; set; } = new ObservableCollection<Teacher>();
        public ObservableCollection<MyClass> ClassView { get; set; } = new ObservableCollection<MyClass>();

        public View()
        {
            ClassView.Add(new MyClass(GradeEnum.七年级, ClassEnum.一班));
            ClassView.Add(new MyClass(GradeEnum.七年级, ClassEnum.二班));
            ClassView.Add(new MyClass(GradeEnum.七年级, ClassEnum.三班));
            ClassView.Add(new MyClass(GradeEnum.八年级, ClassEnum.一班));
            ClassView.Add(new MyClass(GradeEnum.九年级, ClassEnum.一班));

            TeaView.Add(new Teacher("杨好", SubjectEnum.语文));
            TeaView.Add(new Teacher("李晓", SubjectEnum.数学));
            TeaView.Add(new Teacher("王都", SubjectEnum.英语));

            StuView.Add(new Student("杨鹏", "01"));
            StuView.Add(new Student("陈独领", "02"));
            StuView.Add(new Student("肖焖", "03"));
            StuView.Add(new Student("李逵", "04"));
            StuView.Add(new Student("吴柳", "05"));
        }
    }
}
