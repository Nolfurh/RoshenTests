using OpenQA.Selenium.Firefox;
using OpenQA.Selenium;

namespace RoshenTests.POM;

public class AuthorizationPage
{
    private readonly IWebDriver driver;
    
    private readonly By registrationButtonBy = By.CssSelector("div.tabs-btn:nth-child(2)");
    private readonly By phoneFieldBy = By.CssSelector("#phone2");
    private readonly By passwordFieldBy = By.CssSelector("#login-form > div:nth-child(2) > div:nth-child(1) > div:nth-child(1) > input:nth-child(1)");
    private readonly By submitButtonBy = By.CssSelector("button.button:nth-child(5)");

    public AuthorizationPage(IWebDriver driver){
        this.driver = driver;
    }

    public RegistrationPage SelectRegistration()
    {
        var wait = new OpenQA.Selenium.Support.UI.WebDriverWait(driver, TimeSpan.FromSeconds(10));
        var element = wait.Until(d => d.FindElement(registrationButtonBy));
        element.Click();
        return new RegistrationPage(driver);
    }
    
    public void EnterPhone(string phoneNumber)
    {
        var wait = new OpenQA.Selenium.Support.UI.WebDriverWait(driver, TimeSpan.FromSeconds(10));
        var element = wait.Until(d => d.FindElement(phoneFieldBy));
        element.SendKeys(phoneNumber);
    }

    public void EnterPassword(string password)
    {
        driver.FindElement(passwordFieldBy).SendKeys(password);
    }

    public void ClickSubmit()
    {
        driver.FindElement(submitButtonBy).Click();
    }
}