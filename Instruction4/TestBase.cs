using NUnit.Framework;

namespace Instruction4
{
    public class TestBase
    {
        protected AppManager app;

        [SetUp]
        public void SetupTest()
        {
            // Получаем единственный экземпляр менеджера
            app = AppManager.GetInstance();

            // Гарантируем, что каждый тест начинается с главной страницы
            app.EnsureOnHomePage();
        }
    }
}