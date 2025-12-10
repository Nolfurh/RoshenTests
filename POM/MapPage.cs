using OpenQA.Selenium.Firefox;
using OpenQA.Selenium;

namespace RoshenTests.POM;

public class MapPage
{
    private readonly IWebDriver driver;
    private readonly By shopOnMapBy = By.CssSelector("._pr-xs");

    public MapPage(IWebDriver driver){
        this.driver = driver;
    }

    public string GetAddressFromSelectedShopOnMap()
    {
        var wait = new OpenQA.Selenium.Support.UI.WebDriverWait(driver, TimeSpan.FromSeconds(10));
        wait.Until(d => !string.IsNullOrEmpty(d.FindElement(shopOnMapBy).Text));
        return driver.FindElement(shopOnMapBy).Text;
    }
}