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

namespace style_Test
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MyDefineCondition Condition { get; set; } = new MyDefineCondition();
        public MyDefineCondition Condition1 { get; set; } = new MyDefineCondition();
        public MyDefineCondition Condition2 { get; set; } = new MyDefineCondition();
        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Condition.IntVar = Condition.IntVar == 1 ? 0 : 1;
            Condition1.IntVar = Condition1.IntVar == 1 ? 0 : 1;
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            Condition2.IntVar = Condition2.IntVar == 1 ? 0 : 1;
        }
    }



    public class MyDefineCondition : INotifyPropertyChanged
    {

        private int _intVar;

        public int IntVar
        { 
            get => _intVar;
            set
            {
                _intVar = value;
                OnPropertyChanged(nameof(IntVar));
            }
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