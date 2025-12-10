using OpenQA.Selenium.Firefox;
using OpenQA.Selenium;

namespace RoshenTests.POM;

public class ShopsPage
{
    private readonly IWebDriver driver;
    private readonly By addressInputBy = By.CssSelector(".branches__block > div:nth-child(1) > div:nth-child(1) > input:nth-child(1)");
    private readonly By firstShopBy = By.CssSelector("div.store-wrapper:nth-child(2) > label:nth-child(2)");
    //private readonly By shopOnMap = By.CssSelector("._pr-xs");

    public ShopsPage(IWebDriver driver)
    {
        this.driver = driver;
    }

    public void FindShop(string address)
    {
        var wait = new OpenQA.Selenium.Support.UI.WebDriverWait(driver, TimeSpan.FromSeconds(10));
        var element = wait.Until(d => d.FindElement(addressInputBy));
        //element.Clear();
        element.SendKeys(address + Keys.Enter);
    }

    public MapPage SelectFirstShopInSearch()
    {
        var wait = new OpenQA.Selenium.Support.UI.WebDriverWait(driver, TimeSpan.FromSeconds(10));
        // Wait for the first shop to be visible and clickable
        var element = wait.Until(d => d.FindElement(firstShopBy));
        
        // Add a delay to ensure the list has updated after search
        Thread.Sleep(5000); 
        
        element.Click();
        return new MapPage(driver);
    }

    // public string GetAddressFromSelectedShopOnMap(){
    //     return shopOnMap.Text;
    // }
}