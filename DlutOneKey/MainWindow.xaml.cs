using DlutOneKey.Controls;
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
using System.Threading;

namespace DlutOneKey
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Operations operations = new Operations();
        private CancellationTokenSource _autoSelectCts;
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
            MessageBox.Show("DLUT OneKey\nBy zhchmmx", "关于", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Import_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "文本文件 (*.txt)|*.txt",
                Title = "导入文本文件"
            };
            if (openFileDialog.ShowDialog() == true)
            {
                TabItem tabItem = new TabItem();
                tabItem.Header = System.IO.Path.GetFileName(openFileDialog.FileName);
                ScrollViewer scrollViewer = new ScrollViewer();
                StackPanel stackPanel = new StackPanel();
                scrollViewer.Content = stackPanel;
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
                    stackPanel.Children.Add(new Controls.ClassItem(item));
                }

                tabItem.Content = scrollViewer;
                MainTab.Items.Add(tabItem);
                MainTab.SelectedItem = tabItem;
            }
        }

        private async void StartAutoSelection_Click(object sender, RoutedEventArgs e)
        {
            _autoSelectCts = new CancellationTokenSource();
            for (int i = 0; i < MainTab.Items.Count; i++)
            {
                try
                {
                    await Web.AutoSelect.StartAutoSelect(operations, GetCurrentClassIds(), _autoSelectCts.Token);
                }
                catch (OperationCanceledException)
                {
                    Console.WriteLine("已跳过当前课程选课。");
                    break;
                }
                MainTab.SelectedIndex = MainTab.SelectedIndex + 1;
                if (_autoSelectCts.Token.IsCancellationRequested)
                    break;
            }
        }

        private List<string> GetCurrentClassIds()
        {
            List<string> classIds = new List<string>();
            try
            {
                TabItem selectedTab = MainTab.SelectedItem as TabItem;
                ScrollViewer scrollViewer = selectedTab.Content as ScrollViewer;
                StackPanel stackPanel = scrollViewer.Content as StackPanel;
                foreach (var item in stackPanel.Children)
                {
                    ClassItem classItem = item as ClassItem;
                    classIds.Add(classItem.ClassIdTextBox.Text);
                }
                return classIds;
            }
            catch (Exception e)
            {
                MessageBox.Show("请先导入教学班代码列表。");
                Console.WriteLine(e);
                return classIds;
            }

        }

        private void StopAutoSelection_Click(object sender, RoutedEventArgs e)
        {
            if (_autoSelectCts != null && !_autoSelectCts.IsCancellationRequested)
            {
                _autoSelectCts.Cancel();
                Console.WriteLine("已跳过当前课程选课。");
            }
        }
    }
}