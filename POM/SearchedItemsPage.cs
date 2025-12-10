using OpenQA.Selenium.Firefox;
using OpenQA.Selenium;

namespace RoshenTests.POM;

public class SearchedItemsPage
{
    private readonly IWebDriver driver;
    private readonly By searchedItemBy = By.CssSelector(".search-popup__product");

    public SearchedItemsPage(IWebDriver driver){
        this.driver = driver;
    }

    public ProductPage SelectSearchedProduct()
    {
        var wait = new OpenQA.Selenium.Support.UI.WebDriverWait(driver, TimeSpan.FromSeconds(10));
        var element = wait.Until(d => d.FindElement(searchedItemBy));
        element.Click();
        return new ProductPage(driver);
    }
}