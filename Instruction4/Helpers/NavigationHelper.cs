using OpenQA.Selenium;
using System.Threading;

namespace Instruction4
{
    public class NavigationHelper : HelperBase
    {
        private string baseURL;

        public NavigationHelper(AppManager manager, string baseURL) : base(manager)
        {
            this.baseURL = baseURL;
        }

        public void GoToHomePage()
        {
            driver.Navigate().GoToUrl(baseURL);
            Thread.Sleep(2000);
        }

        public void GoToBooksPage()
        {
            try
            {
                var link = driver.FindElement(By.LinkText("Books"));
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", link);
            }
            catch
            {
                var link = driver.FindElement(By.CssSelector("a[href*='books']"));
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", link);
            }
            Thread.Sleep(1500);
        }

        public void GoToCartPage()
        {
            // Переходим по URL
            driver.Navigate().GoToUrl("https://demowebshop.tricentis.com/cart");
            Thread.Sleep(2000);
        }
    }
}