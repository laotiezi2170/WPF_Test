using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace HierarchicalDataTemplate_Test
{
    public class MyDefineTemplateSelector:DataTemplateSelector
    {
        public DataTemplate stuTemplate { get; set; }
        public DataTemplate teaTemplate { get; set; }
        public DataTemplate classTemplate { get; set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            if(item is MyClass myclass)
            {
                return classTemplate;
            }
            else if(item is Teacher tea)
                return teaTemplate;
            else if(item is Student stu)
                return stuTemplate;
            else
            return base.SelectTemplate(item, container);
        }
    }
}
