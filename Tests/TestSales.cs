using OpenQA.Selenium.Firefox;
using OpenQA.Selenium;
using RoshenTests.POM;

namespace RoshenTests;

public class TestSales{
    private IWebDriver driver;
    private MainPage mainPage;
    private SalesPage salesPage;
    private ProductsPage productsPage;
    
    [SetUp]
    public void Setup()
    {
        driver = new FirefoxDriver();
        driver.Url = "https://roshenstores.com/";
        driver.Manage().Timeouts().PageLoad = TimeSpan.FromMilliseconds(10000);
        driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromMilliseconds(10000);
    }

    [TearDown]
    public void TearDown(){
        driver.Close();
        driver.Quit();
    }

    [Test]
    public void SalesTest()
    {
        mainPage = new MainPage(driver);
        salesPage = mainPage.ToSales();
        productsPage = salesPage.Detailed();
        int productsNumber = productsPage.GetProductsNumber();

        Assert.That(productsNumber, Is.GreaterThan(0));
    }
}