using System.Diagnostics.Metrics;
using IntelligentReach.Tests.Pages;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using WebDriverManager;
using WebDriverManager.DriverConfigs.Impl;
using WebDriverManager.Helpers;

namespace IntelligentReach.Tests;

public class LoginTests : IDisposable
{
    private readonly IWebDriver _driver;
    private readonly LoginPage _loginPage;

    public LoginTests()
    {
        var driverPath = new DriverManager().SetUpDriver(new ChromeConfig(), VersionResolveStrategy.MatchingBrowser);
        var service = ChromeDriverService.CreateDefaultService(Path.GetDirectoryName(driverPath));

        _driver = new ChromeDriver(service);
        _driver.Manage().Window.Maximize();

        _loginPage = new LoginPage(_driver);
        _loginPage.Open();
    }

    /// <summary>
    /// 1. Open Chrome and navigate to: https://the-internet.herokuapp.com/login
    /// 2.Enter username: tomsmith
    /// 3. Enter password: SuperSecretPassword!
    /// 4. Click Login
    /// 5. Verify that the success message “You logged into a secure area!” is displayed.
    /// </summary>
    [Fact]
    public void Login_WithValidCredentials_ShowsSuccessMessage()
    {
        // Act
        _loginPage.EnterUsername("tomsmith");
        _loginPage.EnterPassword("SuperSecretPassword!");
        _loginPage.ClickLogin();

        // Assert
        Assert.Contains("You logged into a secure area!", _loginPage.GetSuccessMessage());
        Assert.Contains("Welcome to the Secure Area. When you are done click logout below.", _loginPage.GetWelcomeMessage());
    }

    public void Dispose()
    {
        _driver.Quit();
    }
}
