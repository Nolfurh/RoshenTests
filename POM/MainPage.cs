using OpenQA.Selenium.Firefox;
using OpenQA.Selenium;

namespace RoshenTests.POM;

public class MainPage
{
    private readonly IWebDriver driver;
    
    private readonly By shopsButtonBy = By.CssSelector("div._lg\\:cell--5:nth-child(1) > div:nth-child(1) > div:nth-child(2) > a:nth-child(1)");
    private readonly By salesButtonBy = By.CssSelector("a.link--underline:nth-child(3)");
    private readonly By authButtonBy = By.CssSelector("div._lg\\:cell--5:nth-child(3) > div:nth-child(1) > div:nth-child(2) > button:nth-child(2)");
    private readonly By searchButtonBy = By.CssSelector("div._lg\\:cell--5:nth-child(3) > div:nth-child(1) > div:nth-child(2) > div:nth-child(1) > button:nth-child(2)");

    public MainPage(IWebDriver driver)
    {
        this.driver = driver;
    }

    public ShopsPage ToShops()
    {
        driver.FindElement(shopsButtonBy).Click();
        return new ShopsPage(driver);
    }

    public SalesPage ToSales()
    {
        driver.FindElement(salesButtonBy).Click();
        return new SalesPage(driver);
    }

    public AuthorizationPage ToAuthorization()
    {
        driver.FindElement(authButtonBy).Click();
        return new AuthorizationPage(driver);
    }

    public SearchPage ToSearch()
    {
        driver.FindElement(searchButtonBy).Click();
        return new SearchPage(driver);
    }
    // public void SelectSearchedProduct(){
    //     candy_button.Click();
    // }
}