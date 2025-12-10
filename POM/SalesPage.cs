using OpenQA.Selenium.Firefox;
using OpenQA.Selenium;

namespace RoshenTests.POM;

public class SalesPage
{
    private readonly IWebDriver driver;
    private readonly By detailsButtonBy = By.CssSelector("div.advantages__item:nth-child(2) > a:nth-child(4)");

    public SalesPage(IWebDriver driver)
    {
        this.driver = driver;
    }

    public ProductsPage Detailed()
    {
        driver.FindElement(detailsButtonBy).Click();
        return new ProductsPage(driver);
    }
}