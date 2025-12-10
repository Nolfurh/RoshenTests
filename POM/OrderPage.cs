using OpenQA.Selenium.Firefox;
using OpenQA.Selenium;

namespace RoshenTests.POM;

public class OrderPage
{
    private readonly IWebDriver driver;
    
    private readonly By courierDeliveryBy = By.CssSelector("div.tabs-btn:nth-child(1)");
    private readonly By novaPoshtaDeliveryBy = By.CssSelector("div.tabs-btn:nth-child(2)");
    private readonly By selfDeliveryBy = By.CssSelector("div.tabs-btn:nth-child(3)");
    
    private readonly By cityDropDownBy = By.CssSelector(".tabs-container > div:nth-child(4) > div:nth-child(1) > div:nth-child(1) > div:nth-child(1) > div:nth-child(1) > div:nth-child(1) > div:nth-child(2)");
    private readonly By citySelectionInputBy = By.CssSelector(".is-open > div:nth-child(3) > div:nth-child(1) > input:nth-child(1)");
    private readonly By innerCityDropDownBy = By.CssSelector(".is-open > div:nth-child(3) > ul:nth-child(2)");
    
    private readonly By shopDropDownBy = By.CssSelector(".tabs-container > div:nth-child(4) > div:nth-child(1) > div:nth-child(1) > div:nth-child(1) > div:nth-child(2) > div:nth-child(1)");
    private readonly By shopSelectionInputBy = By.CssSelector(".is-open > div:nth-child(3) > div:nth-child(1) > input:nth-child(1)");
    
    private readonly By firstPreorderButtonBy = By.CssSelector(".tabs-container > div:nth-child(4) > div:nth-child(1) > div:nth-child(1) > div:nth-child(3) > div:nth-child(1) > div:nth-child(1) > div:nth-child(1) > div:nth-child(1) > label:nth-child(1) > span:nth-child(2)");
    private readonly By submitBuyButtonBy = By.CssSelector("div.popup__footer:nth-child(2) > button:nth-child(1)");

    public OrderPage(IWebDriver driver){
        this.driver = driver;
    }

    public void SelectDelivery()
    {
        driver.FindElement(courierDeliveryBy).Click();
    }

    public void SelectNovaPoshta()
    {
        driver.FindElement(novaPoshtaDeliveryBy).Click();
    }

    public void SelectSelfPickup()
    {
        var wait = new OpenQA.Selenium.Support.UI.WebDriverWait(driver, TimeSpan.FromSeconds(10));
        var element = wait.Until(d => d.FindElement(selfDeliveryBy));
        element.Click();
    }

    public void SelectCity(string city)
    {
        driver.FindElement(cityDropDownBy).Click();

        var citySelectionInput = driver.FindElement(citySelectionInputBy);
        Thread.Sleep(2000);
        citySelectionInput.SendKeys(city);
        Thread.Sleep(1000);

        var innerCityDropDown = driver.FindElement(innerCityDropDownBy);
        var cityDropdownOptions = innerCityDropDown.FindElements(By.TagName("li"));
        var cityDropdownOption = cityDropdownOptions.First();
        
        cityDropdownOption.Click();
        Thread.Sleep(5000);
    }

    public void SelectShopForSelfPickup(string shopAddress)
    {
        var shopDropDown = driver.FindElement(shopDropDownBy);
        new OpenQA.Selenium.Interactions.Actions(driver).MoveToElement(shopDropDown).Click().Perform();
        Thread.Sleep(2000);
        
        var wait = new OpenQA.Selenium.Support.UI.WebDriverWait(driver, TimeSpan.FromSeconds(10));
        var shopSelectionInput = wait.Until(d => d.FindElement(shopSelectionInputBy));
        shopSelectionInput.SendKeys(shopAddress);
        Thread.Sleep(1000);
        
        var shopDropdownOptions = shopDropDown.FindElements(By.TagName("li"));
        var shopDropdownOption = shopDropdownOptions.First();

        shopDropdownOption.Click();
        Thread.Sleep(3000);
    }

    public void SelectPreorder()
    {
        driver.FindElement(firstPreorderButtonBy).Click();
        Thread.Sleep(5000);
    }

    public void SubmitOrder()
    {
        driver.FindElement(submitBuyButtonBy).Click();
    }
}