using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.UI;
using System.Windows;
using OpenQA.Selenium.DevTools;

namespace DlutOneKey.Web
{
    public class Operations
    {
        IWebDriver driver = new EdgeDriver(Environment.CurrentDirectory);
        public Operations()
        {
            driver.Navigate().GoToUrl("http://jxgl.dlut.edu.cn/student/for-std/course-select/single-student/turns");
        }

        public void ReadyForInput()
        {
            // 获取所有窗口句柄
            var handles = driver.WindowHandles;

            // 切换到最新选项卡（C# 中集合索引从0开始）
            // 这玩意有时候不好使，所以必须保证浏览器里只有一个标签页
            driver.SwitchTo().Window(handles[handles.Count - 1]);

        }

        public void SelectClassByClassId(string classId)
        {
            try
            {
                ReadyForInput();
                //按下重置按钮
                var resetButton = driver.FindElement(By.XPath("//div[1]/div/div/div/div[16]/input"));
                resetButton.Click();
                //输入教学班代码
                var classIdInput =
                    driver.FindElement(By.XPath("//*[@id=\"suitable-lessons\"]/div[1]/div/div/div/div[2]/input"));
                classIdInput.SendKeys(classId);
                //按下选课按钮
                var selectButton = driver.FindElement(By.ClassName("course-select"));
                selectButton.Click();
                Logger.Log($"已按下 {classId} 的选课按钮。");


            }
            catch (NoSuchElementException e)
            {
                try
                {
                    // 尝试查找退课按钮，如果找到，说明课程已选
                    driver.FindElement(By.ClassName("drop-course"));
                    Logger.Log($"课程 {classId} 已选择过，无需重复选择。");
                }
                catch (NoSuchElementException)
                {
                    // 如果也找不到退课按钮，则记录原始异常
                    Logger.Log(e);
                }
            }
            catch (Exception e)
            {
                Logger.Log(e);
            }

        }
        public void ClickCloseButton()
        {
            var closeButton = driver.FindElement(By.XPath("html/body/div[4]/div[3]/div/div/div[3]/button"));
            try
            {
                closeButton.Click();
            }
            catch (ElementNotInteractableException)
            {
                MessageBox.Show("需要手动操作！请手动确认选课成功之后，点击此处的确定按钮", "需要手动操作", MessageBoxButton.OK);
            }

            Logger.Log("已按下关闭按钮。");
        }

        public string GetSelectResult()
        {
            var selectResult = driver.FindElement(By.XPath("html/body/div[4]/div[3]/div/div/div[2]/h1"));
            return selectResult.Text;
        }

    }

}
