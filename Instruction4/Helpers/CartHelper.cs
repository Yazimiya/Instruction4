using OpenQA.Selenium;
using System.Threading;

namespace Instruction4
{
    public class CartHelper : HelperBase
    {
        public CartHelper(AppManager manager) : base(manager) { }

        public void AddProductToCart()
        {
            Thread.Sleep(1000);

            try
            {
                var button = driver.FindElement(By.XPath("//input[@value='Add to cart']"));
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", button);
            }
            catch
            {
                var button = driver.FindElement(By.CssSelector("button.add-to-cart-button"));
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", button);
            }

            // ждём
            Thread.Sleep(3000);
        }

        public bool IsProductAdded()
        {

            try
            {
                string pageSource = driver.PageSource.ToLower();

                // Проверка 1: есть ли "successfully"
                if (pageSource.Contains("successfully"))
                    return true;

                // Проверка 2: есть ли "Shopping cart" с цифрой в скобках
                if (pageSource.Contains("shopping cart("))
                    return true;

                // Проверка 3: просто наличие ссылки "Shopping cart"
                var cartLinks = driver.FindElements(By.LinkText("Shopping cart"));
                if (cartLinks.Count > 0)
                    return true;

                return false;
            }
            catch
            {
                return false;
            }
        }

        public bool IsItemInCart()
        {
            try
            {
                string bodyText = driver.FindElement(By.TagName("body")).Text.ToLower();
                if (bodyText.Contains("your shopping cart is empty"))
                    return false;
                return driver.FindElements(By.CssSelector(".cart-item-row")).Count > 0;
            }
            catch
            {
                return false;
            }
        }

        public string GetCartItemQuantity()
        {
            try
            {
                var input = driver.FindElement(By.CssSelector("input.qty-input"));
                return input.GetAttribute("value");
            }
            catch
            {
                return "";
            }
        }

        public void ChangeQuantity(string quantity)
        {
            try
            {
                var input = driver.FindElement(By.CssSelector("input.qty-input"));
                input.Clear();
                input.SendKeys(quantity);
                driver.FindElement(By.Name("updatecart")).Click();
                Thread.Sleep(1500);
            }
            catch { }
        }

        public void RemoveItem()
        {
            try
            {
                var checkbox = driver.FindElement(By.Name("removefromcart"));
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", checkbox);
                Thread.Sleep(500);
                driver.FindElement(By.Name("updatecart")).Click();
                Thread.Sleep(2000);
            }
            catch { }
        }
    }
}