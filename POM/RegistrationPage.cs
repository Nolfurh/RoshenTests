using OpenQA.Selenium.Firefox;
using OpenQA.Selenium;

namespace RoshenTests.POM;

public class RegistrationPage{
    
    private IWebDriver driver;
    IWebElement authButton;
    IWebElement phoneField;
    IWebElement passwordField;
    IWebElement submitButton;

    public RegistrationPage(IWebDriver driver){
        this.driver = driver;
        authButton = driver.FindElement(By.CssSelector("div.tabs-btn:nth-child(1)"));
        phoneField = driver.FindElement(By.CssSelector("#phone1"));
        passwordField = driver.FindElement(By.CssSelector("#register-form > div:nth-child(2) > div:nth-child(1) > div:nth-child(1) > input:nth-child(1)"));
        submitButton = driver.FindElement(By.CssSelector("button.button:nth-child(5)"));
    }

    public AuthorizationPage SelectAuthorization(){
        authButton.Click();
        return new AuthorizationPage(driver);
    }
    
    public void EnterPhone(string phoneNumber){
        phoneField.SendKeys(phoneNumber);
    }
    public void EnterPassword(string password){
        passwordField.SendKeys(password);
    }
    public void ClickSubmit(){
        submitButton.Click();
    }
}