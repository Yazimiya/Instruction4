using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Text;
using System.Threading;

namespace Instruction4
{
    public class AppManager
    {
        // ThreadLocal для управления единственным экземпляром
        private static ThreadLocal<AppManager> app = new ThreadLocal<AppManager>();

        // Поля
        private IWebDriver driver;
        private StringBuilder verificationErrors;
        private string baseURL;

        // Помощники
        private NavigationHelper navigation;
        private LoginHelper auth;
        private CartHelper cart;
        private ReviewHelper review;

        // Properties для доступа из тестов
        public IWebDriver Driver { get { return driver; } }
        public NavigationHelper Navigation { get { return navigation; } }
        public LoginHelper Auth { get { return auth; } }
        public CartHelper Cart { get { return cart; } }
        public ReviewHelper Review { get { return review; } }

        // PRIVATE конструктор
        private AppManager()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            baseURL = "https://demowebshop.tricentis.com/";
            verificationErrors = new StringBuilder();

            navigation = new NavigationHelper(this, baseURL);
            auth = new LoginHelper(this);
            cart = new CartHelper(this);
            review = new ReviewHelper(this);
        }

        // Метод получения единственного экземпляра
        public static AppManager GetInstance()
        {
            if (!app.IsValueCreated)
            {
                app.Value = new AppManager();
            }
            return app.Value;
        }

        // гарантированный переход на главную с ожиданием и защитой от уведомлений
        public void EnsureOnHomePage()
        {
            navigation.GoToHomePage();

            // время ожидания до 20 секунд
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));

            try
            {
                // Сначала закрываем возможные старые уведомления, которые могут перекрывать элементы
                CloseNotifications();

                // Пробуем найти "Log in"
                wait.Until(d => d.FindElement(By.LinkText("Log in")));
            }
            catch
            {
                // Fallback 1: Ищем альтернативный селектор входа
                try
                {
                    wait.Until(d => d.FindElement(By.CssSelector("a[href*='login'], .account-link")));
                }
                catch
                {
                    // Fallback 2: Просто ждём загрузки body + пауза
                    wait.Until(d => d.FindElement(By.TagName("body")));
                    Thread.Sleep(3000); 
                }
            }
        }

        // закрывает уведомления, если они есть
        private void CloseNotifications()
        {
            try
            {
                // Ищем кнопку закрытия уведомления (если есть)
                var closeButtons = driver.FindElements(By.CssSelector(".bar-notification .close, .notification-close"));
                foreach (var btn in closeButtons)
                {
                    if (btn.Displayed)
                    {
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", btn);
                        Thread.Sleep(200);
                    }
                }

                // Если кнопки закрытия нет, ждём авто-исчезновения уведомления (до 3 сек)
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(3));
                wait.Until(d =>
                {
                    var notes = d.FindElements(By.CssSelector(".bar-notification"));
                    return notes.Count == 0 || !notes[0].Displayed;
                });
            }
            catch
            {
                // Если не получилось закрыть — продолжаем
            }
        }

        // Деструктор
        ~AppManager()
        {
            try { driver?.Quit(); }
            catch (Exception) { }
        }

        // Метод остановки
        public void Stop()
        {
            try { driver?.Quit(); }
            catch (Exception) { }
            Assert.AreEqual("", verificationErrors.ToString());
        }
    }
}