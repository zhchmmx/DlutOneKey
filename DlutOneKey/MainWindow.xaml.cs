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

namespace DlutOneKey
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Web.Operations operations = new Web.Operations();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {

        }

        private void TestInput_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Input_Click(object sender, RoutedEventArgs e)
        {
            operations.InputClassId();
        }
    }
}