using OpenQA.Selenium.Firefox;
using OpenQA.Selenium;

namespace RoshenTests.POM;

public class CartPage
{
    private readonly IWebDriver driver;
    private readonly By productBy = By.CssSelector(".product-card--cart > div:nth-child(1) > div:nth-child(2) > div:nth-child(1) > div:nth-child(1) > a:nth-child(1)");

    public CartPage(IWebDriver driver){
        this.driver = driver;
    }

    public string GetNameOfFirstProduct()
    { 
        return driver.FindElement(productBy).Text;
    }
}