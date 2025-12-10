using OpenQA.Selenium.Firefox;
using OpenQA.Selenium;

namespace RoshenTests.POM;

public class ProductPage
{
    private readonly IWebDriver driver;
    private readonly By gramsInputBy = By.CssSelector(".form-item__control");
    private readonly By buyButtonBy = By.CssSelector("div.button--accent:nth-child(2)");
    private readonly By orderedButtonBy = By.CssSelector("div._lg\\:show:nth-child(4) > div:nth-child(2) > button:nth-child(1)");

    public ProductPage(IWebDriver driver){
        this.driver = driver;
    }

    public void SelectKilograms(double grams = 0)
    {
        var gramsInput = driver.FindElement(gramsInputBy);
        gramsInput.Clear();
        gramsInput.SendKeys(grams.ToString());
    }

    public OrderPage Buy()
    {
        driver.FindElement(buyButtonBy).Click();
        return new OrderPage(driver);
    }

    public CartPage ToCart()
    {
        driver.FindElement(orderedButtonBy).Click();
        Thread.Sleep(3000); 
        return new CartPage(driver);
    }
}