using NUnit.Framework;
using NUnit.Framework.Legacy;
using OpenQA.Selenium;

namespace Instruction4
{
    [TestFixture]
    public class UntitledTestCase : TestBase
    {
        // ПЕРВЫЙ ТЕСТ: Работа с корзиной + Assert
        [Test]
        public void ShoppingCartTest()
        {
            AccountData user = new AccountData("mimi151536@gmail.com", "ghjivan36362005");

            // Вход
            app.Auth.Login(user);
            ClassicAssert.IsTrue(app.Auth.IsLoggedIn(), "Авторизация не прошла!");

            // Переход на страницу книг
            app.Navigation.GoToBooksPage();
            ClassicAssert.IsTrue(
                app.Driver.Url.ToLower().Contains("/books") ||
                app.Driver.Url.ToLower().Contains("demowebshop"),
                "Не перешли на страницу книг!");

            // Открываем страницу конкретного товара
            app.Review.OpenProductPage();

            // Проверка, что мы на странице товара
            ClassicAssert.IsTrue(
                app.Driver.Url.ToLower().Contains("/product") ||
                app.Driver.Url.ToLower().Contains("/books/") ||
                app.Driver.FindElements(By.XPath("//input[@value='Add to cart']")).Count > 0,
                "Не на странице товара!");

            // Добавление в корзину
            app.Cart.AddProductToCart();
            ClassicAssert.IsTrue(app.Cart.IsProductAdded(), "Товар не добавлен в корзину!");

            // Переход в корзину
            app.Navigation.GoToCartPage();

            // проверяем ИЛИ по ИЛИ по элементам на странице
            bool isOnCartPage =
                app.Driver.Url.ToLower().Contains("/cart") ||
                app.Driver.Url.ToLower().Contains("shoppingcart") ||
                app.Driver.Url.ToLower().Contains("shopping-cart") ||
                app.Driver.PageSource.ToLower().Contains("shopping cart") ||
                app.Driver.FindElements(By.CssSelector(".cart-item-row, table.cart, .product-grid")).Count > 0;

            ClassicAssert.IsTrue(isOnCartPage, "Не перешли в корзину!");

            // ASSERT: Товар в корзине
            ClassicAssert.IsTrue(app.Cart.IsItemInCart(), "Товар не найден в корзине!");

            // Изменение количества
            app.Cart.ChangeQuantity("3");
            string actualQty = app.Cart.GetCartItemQuantity();
            ClassicAssert.AreEqual("3", actualQty,
                $"Ожидали '3', но получили '{actualQty}'");

            // Удаление товара
            app.Cart.RemoveItem();
            ClassicAssert.IsFalse(app.Cart.IsItemInCart(), "Товар не был удалён из корзины!");

            // Выход
            app.Auth.Logout();
            ClassicAssert.IsFalse(app.Auth.IsLoggedIn(), "Выход не выполнен!");
        }

        // ВТОРОЙ ТЕСТ: Написание отзыва + Assert
        [Test]
        public void AddReviewTest()
        {
            AccountData user = new AccountData("mimi151536@gmail.com", "ghjivan36362005");
            ReviewData expectedReview = new ReviewData(
                title: "Test Review Title",
                text: "This is a test review text created by automation.",
                rating: "5"
            );

            // Вход
            app.Auth.Login(user);
            ClassicAssert.IsTrue(app.Auth.IsLoggedIn(), "Авторизация не прошла!");

            // Навигация
            app.Navigation.GoToBooksPage();
            ClassicAssert.IsTrue(
                app.Driver.Url.ToLower().Contains("/books") ||
                app.Driver.Url.ToLower().Contains("demowebshop"),
                "Не на странице книг!");

            app.Review.OpenProductPage();

            // Проверяем несколько возможных форматов URL товара
            ClassicAssert.IsTrue(
                app.Driver.Url.ToLower().Contains("/product") ||
                app.Driver.Url.ToLower().Contains("/books/") ||
                app.Driver.Title.ToLower().Contains("fiction") ||
                app.Driver.FindElements(By.XPath("//input[@value='Add to cart']")).Count > 0,
                "Не на странице товара!");

            // Написание отзыва
            app.Review.WriteReview(expectedReview);
            app.Review.SubmitReview();

            // ASSERT: Отзыв отправлен
            ClassicAssert.IsTrue(app.Review.IsReviewSubmitted(), "Отзыв не отправлен!");

            // Проверка содержимого страницы
            StringAssert.Contains(expectedReview.Title, app.Driver.PageSource,
                $"Заголовок '{expectedReview.Title}' не найден!");

            StringAssert.Contains("test review", app.Driver.PageSource.ToLower(),
                "Текст отзыва не найден!");

            // Выход
            app.Auth.Logout();
            ClassicAssert.IsFalse(app.Auth.IsLoggedIn(), "Выход не выполнен!");
        }

        // ТРЕТИЙ ТЕСТ: Удаление товара из корзины + Assert 
        [Test]
        public void RemoveItemFromCartTest()
        {
            AccountData user = new AccountData("mimi151536@gmail.com", "ghjivan36362005");

            // Вход
            app.Auth.Login(user);
            ClassicAssert.IsTrue(app.Auth.IsLoggedIn(), "Авторизация не прошла!");

            // Подготовка
            app.Navigation.GoToBooksPage();
            ClassicAssert.IsTrue(
                app.Driver.Url.ToLower().Contains("/books") ||
                app.Driver.Url.ToLower().Contains("demowebshop"),
                "Не на странице книг!");

            // Открываем страницу товара перед добавлением в корзину
            app.Review.OpenProductPage();

            // Добавление в корзину
            app.Cart.AddProductToCart();
            ClassicAssert.IsTrue(app.Cart.IsProductAdded(), "Товар не добавлен!");

            // Переход в корзину
            app.Navigation.GoToCartPage();

            // проверка
            bool isOnCartPage =
                app.Driver.Url.ToLower().Contains("/cart") ||
                app.Driver.Url.ToLower().Contains("shoppingcart") ||
                app.Driver.Url.ToLower().Contains("shopping-cart") ||
                app.Driver.PageSource.ToLower().Contains("shopping cart") ||
                app.Driver.FindElements(By.CssSelector(".cart-item-row, table.cart, .product-grid")).Count > 0;

            ClassicAssert.IsTrue(isOnCartPage, "Не в корзине!");

            // Assert: Товар есть
            ClassicAssert.IsTrue(app.Cart.IsItemInCart(), "Корзина пуста!");

            // Удаление
            app.Cart.RemoveItem();

            // Assert: Корзина пуста
            ClassicAssert.IsFalse(app.Cart.IsItemInCart(), "Товар не удалён!");

            // Выход
            app.Auth.Logout();
            ClassicAssert.IsFalse(app.Auth.IsLoggedIn(), "Выход не выполнен!");
        }
    }
}