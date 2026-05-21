using OpenQA.Selenium;
using System.Threading;

namespace Instruction4
{
    public class ReviewHelper : HelperBase
    {
        public ReviewHelper(AppManager manager) : base(manager) { }

        public void OpenProductPage()
        {
            Thread.Sleep(1000);

            // Пробуем найти первую книгу
            try
            {
                var link = driver.FindElement(By.CssSelector(".product-item a"));
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", link);
            }
            catch
            {
                // Альтернатива
                var link = driver.FindElement(By.XPath("//a[contains(@href,'/product/')]"));
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", link);
            }

            Thread.Sleep(2000);
        }

        public void WriteReview(ReviewData review)
        {
            ClickElement(By.LinkText("Add your review"));
            Thread.Sleep(500);

            SafeSendKeys(By.Id("AddProductReview_Title"), review.Title);
            SafeSendKeys(By.Id("AddProductReview_ReviewText"), review.Text);

            // выбор рейтинга
            try
            {
                driver.FindElement(By.Id($"addproductrating_{review.Rating}")).Click();
            }
            catch { }
        }

        public void SubmitReview()
        {
            ClickElement(By.Name("add-review"));
            Thread.Sleep(2000);
        }

        public bool IsReviewSubmitted()
        {
            return driver.PageSource.ToLower().Contains("successfully");
        }

        public ReviewData GetCreatedReviewData()
        {
            return new ReviewData("", "", "5");
        }

        //Вспомогательные методы
        private void ClickElement(params By[] locators)
        {
            foreach (var locator in locators)
            {
                try
                {
                    var element = driver.FindElement(locator);
                    if (element.Displayed)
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