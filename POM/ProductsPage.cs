using OpenQA.Selenium.Firefox;
using OpenQA.Selenium;

namespace RoshenTests.POM;

public class ProductsPage
{
    private readonly IWebDriver driver;
    private readonly By productsPanelBy = By.CssSelector(".js-catalog-list");

    public ProductsPage(IWebDriver driver)
    {
        this.driver = driver;
    }

    public int GetProductsNumber()
    {
        return driver.FindElements(productsPanelBy).Count;
    }
}