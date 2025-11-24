using OpenQA.Selenium.Firefox;
using OpenQA.Selenium;

namespace RoshenTests;

public class Tests
{
    private IWebDriver driver;
    
    [SetUp]
    public void Setup()
    {
        driver = new FirefoxDriver();
        driver.Url = "https://roshenstores.com/";
        driver.Manage().Timeouts().PageLoad = TimeSpan.FromMilliseconds(5000);
        driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromMilliseconds(5000);
    }

    [TearDown]
    public void TearDown(){
        driver.Close();
        driver.Quit();
    }

    [Test]
    public void Test1_BuyShipuchka()
    {
        var searchButton = driver.FindElement(By.CssSelector("div._lg\\:cell--5:nth-child(3) > div:nth-child(1) > div:nth-child(2) > div:nth-child(1) > button:nth-child(2)"));
        searchButton.Click();

        var searchInput = driver.FindElement(By.CssSelector(".form-input"));
        searchInput.SendKeys("Шипучка");

        var candy_button = driver.FindElement(By.CssSelector(".search-popup__product"));
        candy_button.Click();

        var gramsInput = driver.FindElement(By.CssSelector(".form-item__control"));
        gramsInput.Clear();

        var buyButton = driver.FindElement(By.CssSelector("div.button--accent:nth-child(2)"));
        buyButton.Click();

        var deliveryType = driver.FindElement(By.CssSelector("div.tabs-btn:nth-child(3)"));
        deliveryType.Click();

        var cityDropDown = driver.FindElement(By.CssSelector(".tabs-container > div:nth-child(4) > div:nth-child(1) > div:nth-child(1) > div:nth-child(1) > div:nth-child(1) > div:nth-child(1) > div:nth-child(2)"));
        cityDropDown.Click();

        var citySelectionInput = driver.FindElement(By.CssSelector(".is-open > div:nth-child(3) > div:nth-child(1) > input:nth-child(1)"));
        Thread.Sleep(2000);
        citySelectionInput.SendKeys("Київ");
        Thread.Sleep(1000);
        
        var cityDropdown = driver.FindElement(By.CssSelector(".is-open > div:nth-child(3) > ul:nth-child(2)"));
        var cityDropdownOptions = cityDropdown.FindElements(By.TagName("li"));
        
        var cityDropdownOption = cityDropdownOptions[0];
        cityDropdownOption.Click();
        Thread.Sleep(5000);

        var shopDropDown = driver.FindElement(By.CssSelector(".tabs-container > div:nth-child(4) > div:nth-child(1) > div:nth-child(1) > div:nth-child(1) > div:nth-child(2) > div:nth-child(1) > div:nth-child(2)"));
        shopDropDown.Click();
        var shopSelectionInput = driver.FindElement(By.CssSelector(".is-open > div:nth-child(3) > div:nth-child(1) > input:nth-child(1)"));
        Thread.Sleep(2000);
        shopSelectionInput.SendKeys("Вул. Васильківська, 100-А");
        Thread.Sleep(1000);

        var shopDropdown = driver.FindElement(By.CssSelector(".is-open > div:nth-child(3) > ul:nth-child(2)"));
        var shopDropdownOptions = shopDropdown.FindElements(By.TagName("li"));
        var shopDropdownOption = shopDropdownOptions[0];
        shopDropdownOption.Click();
        Thread.Sleep(3000);

        var preorderButton = driver.FindElement(By.CssSelector(".tabs-container > div:nth-child(4) > div:nth-child(1) > div:nth-child(1) > div:nth-child(3) > div:nth-child(1) > div:nth-child(1) > div:nth-child(1) > div:nth-child(1) > label:nth-child(1) > span:nth-child(2)"));
        preorderButton.Click();
        Thread.Sleep(5000);

        var submitBuyButton = driver.FindElement(By.CssSelector("div.popup__footer:nth-child(2) > button:nth-child(1)"));
        submitBuyButton.Click();

        Thread.Sleep(2000);
        var addToCartButton = driver.FindElement(By.CssSelector("div._df\\:ml-lg"));
        addToCartButton.Click();
        Thread.Sleep(5000);

        var orderedButton = driver.FindElement(By.CssSelector("div._lg\\:show:nth-child(4) > div:nth-child(2) > button:nth-child(1)"));
        orderedButton.Click();
        Thread.Sleep(3000);
        
        var candy = driver.FindElement(By.CssSelector(".product-card--cart > div:nth-child(1) > div:nth-child(2) > div:nth-child(1) > div:nth-child(1) > a:nth-child(1)"));
        Console.WriteLine(candy.Text);

        Assert.That(candy.Text, Is.EqualTo("Карамель Шипучка"));
    }


    [Test]
    public void Test2_Registration(){
        var authButton = driver.FindElement(By.CssSelector("div._lg\\:cell--5:nth-child(3) > div:nth-child(1) > div:nth-child(2) > button:nth-child(2)"));
        Console.WriteLine(authButton);
        authButton.Click();

        var registrationButton = driver.FindElement(By.CssSelector("div.tabs-btn:nth-child(2)"));
        registrationButton.Click();

        var phoneField = driver.FindElement(By.CssSelector("#phone1"));
        phoneField.SendKeys("380001234567");

        var passwordField = driver.FindElement(By.CssSelector("#register-form > div:nth-child(2) > div:nth-child(1) > div:nth-child(1) > input:nth-child(1)"));
        passwordField.SendKeys("12345678");

        Assert.Pass();
    }

    [Test]
    public void Test3_Authorization(){
        var authButton = driver.FindElement(By.CssSelector("div._lg\\:cell--5:nth-child(3) > div:nth-child(1) > div:nth-child(2) > button:nth-child(2)"));
        authButton.Click();

        var phoneField = driver.FindElement(By.CssSelector("#phone2"));
        phoneField.SendKeys("380001234567");

        var passwordField = driver.FindElement(By.CssSelector("#login-form > div:nth-child(2) > div:nth-child(1) > div:nth-child(1) > input:nth-child(1)"));
        passwordField.SendKeys("12345678");

        Assert.Pass();
    }

    [Test]
    public void Test4_FindShop(){
        var shopsButton = driver.FindElement(By.CssSelector("div._lg\\:cell--5:nth-child(1) > div:nth-child(1) > div:nth-child(2) > a:nth-child(1)"));
        shopsButton.Click();

        var addressInput = driver.FindElement(By.CssSelector(".branches__block > div:nth-child(1) > div:nth-child(1) > input:nth-child(1)"));
        addressInput.SendKeys("Васильківська");

        var shop = driver.FindElement(By.CssSelector("div.store-wrapper:nth-child(4) > label:nth-child(2)"));
        shop.Click();

        Thread.Sleep(3000);
        shop.Click();
        Thread.Sleep(1000);

        var shopOnMap = driver.FindElement(By.CssSelector("._pr-xs"));

        Assert.That(shopOnMap.Text, Is.EqualTo("Вул. Васильківська, 100-А"));
    }

    [Test]
    public void Test5_Sales(){
        var salesButton = driver.FindElement(By.CssSelector("a.link--underline:nth-child(3)"));
        salesButton.Click();

        var detailesButton = driver.FindElement(By.CssSelector("div.advantages__item:nth-child(2) > a:nth-child(4)"));
        detailesButton.Click();

        var productsPanel = driver.FindElements(By.CssSelector(".js-catalog-list"));

        Assert.That(productsPanel.Count, Is.GreaterThan(0));
    }
}
