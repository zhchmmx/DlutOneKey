using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.UI;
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
            // 4. 获取所有窗口句柄
            var handles = driver.WindowHandles;

            // 5. 切换到最新选项卡（C# 中集合索引从0开始）
            driver.SwitchTo().Window(handles[handles.Count - 1]);

        }

        public void InputClassId()
        {
            try
            {
                ReadyForInput();

                var resetButton = driver.FindElement(By.XPath("html/body/div/div[2]/div[2]/div[2]/div[2]/div/div/div/div/div[16]/input"));
                resetButton.Click();

                var classIdInput = driver.FindElement(By.XPath("html/body/div/div[2]/div[2]/div[2]/div[2]/div/div/div/div/div[2]/input"));
                classIdInput.SendKeys("1000310510060.05");

                var selectButton = driver.FindElement(By.ClassName("course-select"));
                selectButton.Click();
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

        }
    }

}
