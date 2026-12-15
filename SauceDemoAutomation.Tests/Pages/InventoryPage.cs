using OpenQA.Selenium;
using System;

namespace SauceDemoAutomation.Tests.Pages
{
    public class InventoryPage
    {
        private readonly IWebDriver _driver;

        private readonly By _inventoryContainer = By.Id("inventory_container");
        private readonly By _cartBadge = By.ClassName("shopping_cart_badge");
        private readonly By _addBackpackButton = By.Id("add-to-cart-sauce-labs-backpack");
        private readonly By _removeBackpackButton = By.Id("remove-sauce-labs-backpack");

        public InventoryPage(IWebDriver driver)
        {
            _driver = driver;
        }

        public bool IsInventoryPageOpened()
        {
            try
            {
                return _driver.FindElement(_inventoryContainer).Displayed;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }

        public void AddBackpackToCart()
        {
            _driver.FindElement(_addBackpackButton).Click();
        }

        public void ClickRemoveBackpack()
        {
            _driver.FindElement(_removeBackpackButton).Click();
        }

        public int GetCartBadgeCount()
        {
            try
            {
                var badge = _driver.FindElement(_cartBadge);
                return int.Parse(badge.Text);
            }
            catch (NoSuchElementException)
            {
                return 0;
            }
        }

        public bool IsRemoveButtonPresent()
        {
            try
            {
                return _driver.FindElement(_removeBackpackButton).Displayed;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }
    }
}