using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace IntelligentReach.Tests.Pages;

public class LoginPage
{
    private readonly IWebDriver _driver;
    private const string Url = "https://the-internet.herokuapp.com/login";

    public LoginPage(IWebDriver driver)
    {
        _driver = driver;
    }

    // Fluent wait: checks every 500ms for up to 10 seconds before giving up
    private DefaultWait<IWebDriver> FluentWait()
    {
        var wait = new DefaultWait<IWebDriver>(_driver)
        {
            Timeout         = TimeSpan.FromSeconds(10),
            PollingInterval = TimeSpan.FromMilliseconds(500)
        };
        wait.IgnoreExceptionTypes(typeof(NoSuchElementException));
        return wait;
    }

    // Waits until an element exists in the DOM AND is visible on screen
    private IWebElement WaitUntilVisible(By locator) =>
        FluentWait().Until(d =>
        {
            var element = d.FindElement(locator);
            return element.Displayed ? element : null;
        })!;

    private IWebElement UsernameField  => WaitUntilVisible(By.Id("username"));
    private IWebElement PasswordField  => WaitUntilVisible(By.Id("password"));
    private IWebElement LoginButton    => WaitUntilVisible(By.CssSelector("button[type='submit']"));
    private IWebElement SuccessMessage => WaitUntilVisible(By.CssSelector(".flash.success"));
    private IWebElement WelcomeMessage => WaitUntilVisible(By.CssSelector("h4.subheader"));

    // Navigates to the login page and waits until it has fully loaded
    public void Open()
    {
        _driver.Navigate().GoToUrl(Url);
        WaitUntilVisible(By.Id("username"));
    }

    public void EnterUsername(string username) => UsernameField.SendKeys(username);
    public void EnterPassword(string password) => PasswordField.SendKeys(password);
    public void ClickLogin()                   => LoginButton.Click();
    public string GetSuccessMessage()          => SuccessMessage.Text;
    public string GetWelcomeMessage()          => WelcomeMessage.Text;
}
