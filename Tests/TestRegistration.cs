using OpenQA.Selenium.Firefox;
using OpenQA.Selenium;
using RoshenTests.POM;

namespace RoshenTests;

public class TestRegistration{
    private IWebDriver driver;
    private MainPage mainPage;
    private AuthorizationPage authorizationPage;
    private RegistrationPage registrationPage;
    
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
    public void RegistrationTest(){
        var phone = "380001234567";
        var password = "12345678";
        
        mainPage = new(driver);
        authorizationPage = mainPage.ToAuthorization();
        registrationPage = authorizationPage.SelectRegistration();

        registrationPage.EnterPhone(phone);
        registrationPage.EnterPassword(password);

        Assert.Pass();
    }
}