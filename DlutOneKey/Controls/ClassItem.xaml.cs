using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace DlutOneKey.Controls
{
    /// <summary>
    /// ClassItem.xaml 的交互逻辑
    /// </summary>
    public partial class ClassItem : UserControl
    {
        public ClassItem(string classId)
        {
            InitializeComponent();
            ClassIdTextBox.Text = classId;
        }

        private void SelectButton_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = Application.Current.MainWindow as MainWindow;
            mainWindow.Operations.SelectClassByClassId(ClassIdTextBox.Text);
        }
    }
}
