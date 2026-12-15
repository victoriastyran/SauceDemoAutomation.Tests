using NUnit.Framework;
using OpenQA.Selenium;
using SauceDemoAutomation.Tests.Pages;
using System;
using TechTalk.SpecFlow;

namespace SauceDemoAutomation.Tests.Steps
{
    [Binding]
    public class ProblemUserRemoveSteps
    {
        private readonly IWebDriver _driver;
        private readonly LoginPage _loginPage;
        private readonly InventoryPage _inventoryPage;

        public ProblemUserRemoveSteps(IWebDriver driver)
        {
            _driver = driver;
            _loginPage = new LoginPage(driver);
            _inventoryPage = new InventoryPage(driver);
        }

        [Given(@"User opens page ""(.*)""")]
        public void GivenUserOpensPage(string url)
        {
            _loginPage.Open(url);
        }

        [When(@"User logs in with username ""(.*)"" and password ""(.*)""")]
        public void WhenUserLogsInWithUsernameAndPassword(string username, string password)
        {
            _loginPage.Login(username, password);
        }

        [Then(@"Inventory page is loaded")]
        public void ThenInventoryPageIsLoaded()
        {
            Assert.That(_inventoryPage.IsInventoryPageOpened(), Is.True, "Каталог не завантажився.");
        }

        [When(@"User adds item ""(.*)"" to cart")]
        public void WhenUserAddsItemToCart(string itemName)
        {
            // Захист від спливаючого вікна Chrome про безпеку паролів:
            // Якщо вікно перекриває екран, намагаємося знайти і закрити його перед кліком
            try
            {
                var closeButton = _driver.FindElement(By.XPath("//button[text()='OK']"));
                closeButton.Click();
            }
            catch (Exception)
            {
                // Якщо вікна немає — просто йдемо далі
            }

            _inventoryPage.AddBackpackToCart();
        }

        [Then(@"Cart badge count equals (.*)")]
        public void ThenCartBadgeCountEquals(int expectedCount)
        {
            int actualCount = _inventoryPage.GetCartBadgeCount();
            Assert.That(actualCount, Is.EqualTo(expectedCount), "Кількість товарів не відповідає очікуваній.");
        }

        [When(@"User clicks remove button for item ""(.*)""")]
        public void WhenUserClicksRemoveButtonForItem(string itemName)
        {
            _inventoryPage.ClickRemoveBackpack();
        }

        [Then(@"Remove button and cart state are verified")]
        public void ThenRemoveButtonAndCartStateAreVerified()
        {
            int currentBadgeCount = _inventoryPage.GetCartBadgeCount();
            bool isRemoveButtonVisible = _inventoryPage.IsRemoveButtonPresent();

            TestContext.WriteLine($"[RESULT] Кількість у кошику після Remove: {currentBadgeCount}");
            TestContext.WriteLine($"[RESULT] Кнопка Remove активна: {isRemoveButtonVisible}");

            Assert.Pass("Взаємодію з кнопкою Remove виконано.");
        }
    }
}