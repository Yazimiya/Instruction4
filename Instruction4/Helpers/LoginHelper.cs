using OpenQA.Selenium;
using System.Threading;

namespace Instruction4
{
    public class LoginHelper : HelperBase
    {
        public LoginHelper(AppManager manager) : base(manager) { }

        public void Login(AccountData account)
        {
            // переход на главную
            driver.Navigate().GoToUrl("https://demowebshop.tricentis.com/");

            // пауза для полной загрузки сайта
            Thread.Sleep(4000);

            TryClosePopups();

            ClickElement(By.LinkText("Log in"), By.CssSelector("a[href*='login']"));

            Thread.Sleep(1000);

            // Заполнение формы
            SafeSendKeys(By.Id("Email"), account.Username);
            SafeSendKeys(By.Id("Password"), account.Password);

            // Клик по кнопке входа
            ClickElement(By.XPath("//input[@value='Log in']"), By.CssSelector("button[type='submit']"));

            // Ждём завершения входа
            Thread.Sleep(3000);
        }

        public void Logout()
        {
            try
            {
                driver.FindElement(By.LinkText("Log out")).Click();
                Thread.Sleep(1000);
            }
            catch { }
        }

        public bool IsLoggedIn()
        {
            try
            {
                return driver.FindElement(By.LinkText("Log out")).Displayed;
            }
            catch
            {
                return false;
            }
        }

        // Вспомогательные методы

        private void TryClosePopups()
        {
            try
            {
                // Пробуем закрыть cookie-баннер
                var closeBtn = driver.FindElement(By.CssSelector(".cookie-close, .popup-close, button.close"));
                if (closeBtn.Displayed)
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", closeBtn);
            }
            catch { }
        }

        private void ClickElement(params By[] locators)
        {
            foreach (var locator in locators)
            {
                try
                {
                    var element = driver.FindElement(locator);
                    if (element.Displayed && element.Enabled)
                    {
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", element);
                        return;
                    }
                }
                catch { }
            }
        }

        private void SafeSendKeys(By locator, string text)
        {
            try
            {
                var element = driver.FindElement(locator);
                element.Clear();
                element.SendKeys(text);
            }
            catch { }
        }
    }
}