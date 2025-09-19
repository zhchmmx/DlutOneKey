using DlutOneKey.Web;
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
        Operations operations = new Operations();


        public MainWindow()
        {
            InitializeComponent();
        }
        public Operations Operations
        {
            get { return operations; }
        }
        private void About_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Import_Click(object sender, RoutedEventArgs e)
        {
            ItemsPanel.Children.Clear();
            var openFileDialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "文本文件 (*.txt)|*.txt",
                Title = "导入文本文件"
            };
            if (openFileDialog.ShowDialog() == true)
            {
                string filePath = openFileDialog.FileName;
                var ClassIds = new List<string>();
                try
                {
                    foreach (var line in System.IO.File.ReadLines(filePath, Encoding.UTF8))
                    {
                        if (!string.IsNullOrWhiteSpace(line))
                        {
                            ClassIds.Add(line);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"读取文件时出错: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                foreach (var item in ClassIds)
                {
                    ItemsPanel.Children.Add(new Controls.ClassItem(item));
                }
            }
        }
    }
}