using OpenQA.Selenium.Firefox;
using OpenQA.Selenium;

namespace RoshenTests.POM;

public class SearchPage
{
    private readonly IWebDriver driver;
    private readonly By searchInputBy = By.CssSelector(".form-input");
    private readonly By searchButtonBy = By.CssSelector("div._lg\\:cell--5:nth-child(3) > div:nth-child(1) > div:nth-child(2) > div:nth-child(1) > button:nth-child(2)");
    //searched_item = driver.FindElement(By.CssSelector(".search-popup__product"));

    public SearchPage(IWebDriver driver){
        this.driver = driver;
    }

    public SearchedItemsPage Search(string productName){
        driver.FindElement(searchInputBy).SendKeys(productName);

        return new SearchedItemsPage(driver);
    }
    // public ProductPage SelectSearchedProduct(){
    //     searched_item.Click();
    //     return new ProductPage(driver);
    // }
}