using OpenQA.Selenium.Firefox;
using OpenQA.Selenium;
using RoshenTests.POM;

namespace RoshenTests;
public class TestFindShop{
    private IWebDriver driver;
    private MainPage mainPage;
    private ShopsPage shopsPage;
    private MapPage mapPage;
    
    [SetUp]
    public void Setup()
    {
        driver = new FirefoxDriver();
        driver.Url = "https://roshenstores.com/";
        driver.Manage().Timeouts().PageLoad = TimeSpan.FromMilliseconds(10000);
        driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromMilliseconds(10000);

        //mainPage = new(driver);
        //shopsPage = new(driver);
    }

    [TearDown]
    public void TearDown(){
        driver.Close();
        driver.Quit();
    }
    [Test]
    public void FindVasylkivska100AShopTest(){
        var inputAddress = "Васильківська, 100-А";
        var exactAddress = "Вул. Васильківська, 100-А";

        mainPage = new(driver);
        shopsPage =  mainPage.ToShops();
        shopsPage.FindShop(inputAddress);

        Thread.Sleep(5000);

        mapPage =  shopsPage.SelectFirstShopInSearch();
        string selectedShopAddress = mapPage.GetAddressFromSelectedShopOnMap();

        Assert.That(selectedShopAddress, Is.EqualTo(exactAddress));
    }
}