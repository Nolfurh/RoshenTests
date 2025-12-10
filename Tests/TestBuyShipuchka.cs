using OpenQA.Selenium.Firefox;
using OpenQA.Selenium;
using RoshenTests.POM;

namespace RoshenTests;

public class TestBuyShipuchka{
    private IWebDriver driver;
    private MainPage mainPage;
    private SearchPage searchPage;
    private SearchedItemsPage searchedItemsPage;
    private ProductPage productPage;
    private OrderPage orderPage;
    private CartPage cartPage;
    
    [SetUp]
    public void Setup()
    {
        driver = new FirefoxDriver();
        driver.Url = "https://roshenstores.com/";
        driver.Manage().Timeouts().PageLoad = TimeSpan.FromMilliseconds(5000);
        driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromMilliseconds(5000);

        // mainPage = new(driver);
        // productPage = new(driver);
        // orderPage = new(driver);
        // cartPage = new(driver);
    }

    [TearDown]
    public void TearDown(){
        driver.Close();
        driver.Quit();
    }

    [Test]
    public void BuyShipuchkaTest()
    {
        var candyToSearch = "Шипучка";
        var city = "Київ";
        var address = "Вул. Васильківська, 100-А";
        var ordered = "Карамель Шипучка";

        // mainPage.Search(candyToSearch);

        // mainPage.SelectSearchedProduct();

        mainPage = new(driver);
        searchPage = mainPage.ToSearch();

        searchedItemsPage = searchPage.Search(candyToSearch);
        productPage = searchedItemsPage.SelectSearchedProduct();

        productPage.SelectKilograms();

        orderPage = productPage.Buy();
        orderPage.SelectSelfPickup();
        orderPage.SelectCity(city);
        orderPage.SelectShopForSelfPickup(address);

        orderPage.SelectPreorder();
        // Thread.Sleep(3000);
        orderPage.SubmitOrder();
        Thread.Sleep(3000);
        
        // var acceptButton = driver.FindElement(By.CssSelector("div.button--accent:nth-child(2)"));
        // acceptButton.Click();
        productPage.Buy();
        Thread.Sleep(5000);

        //cartPage = productPage.ToCart();
        // var b = driver.FindElement(By.CssSelector("div._lg\\:show:nth-child(4) > div:nth-child(2) > button:nth-child(1)"));
        // b.Click();
        cartPage = productPage.ToCart();
        Thread.Sleep(5000);
        //cartPage = new(driver);//
        
        var candy = cartPage.GetNameOfFirstProduct();

        Assert.That(candy, Is.EqualTo(ordered));
    }
}