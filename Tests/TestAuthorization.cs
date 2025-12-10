using OpenQA.Selenium.Firefox;
using OpenQA.Selenium;
using RoshenTests.POM;

namespace RoshenTests;

public class TestAuthorization{
    private IWebDriver driver;
    private MainPage mainPage;
    private AuthorizationPage authorizationPage;
    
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
    public void AuthorizationTest(){
        var phone = "380001234567";
        var password = "12345678";

        mainPage = new(driver);
        authorizationPage = mainPage.ToAuthorization();

        authorizationPage.EnterPhone(phone);
        authorizationPage.EnterPassword(password);

        Assert.Pass();
    }
}