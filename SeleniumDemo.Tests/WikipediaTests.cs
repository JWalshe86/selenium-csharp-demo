using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using Xunit;

public class WikipediaTests
{
    private static ChromeOptions HeadlessOptions()
    {
        var options = new ChromeOptions();
        options.AddArgument("--headless=new");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");
        options.AddArgument("--window-size=1366,768");
        return options;
    }

    private static IWebDriver NewDriver() => new ChromeDriver(HeadlessOptions());

    [Fact]
    public void HomePage_TitleContains_Wikipedia()
    {
        using var driver = NewDriver();
        driver.Navigate().GoToUrl("https://www.wikipedia.org/");
        Assert.Contains("Wikipedia", driver.Title);
    }

    [Theory]
    [InlineData("Unum")]
    [InlineData("Selenium")]
    [InlineData("Ireland")]
    public void Search_ReturnsResults(string term)
    {
        using var driver = NewDriver();
        var home = new WikipediaHomePage(driver);
        home.Open();
        home.Search(term);

        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        var heading = wait.Until(d => d.FindElement(By.Id("firstHeading")));
        Assert.Contains(term, heading.Text, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Search_Gibberish_ShowsNoResultsMessage()
    {
        using var driver = NewDriver();
        var home = new WikipediaHomePage(driver);
        home.Open();
        home.Search("asdkjhasdkjhqweui12341234");

        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        var noResult = wait.Until(d => d.FindElement(By.CssSelector("p.mw-search-nonefound, .mw-search-createlink")));
        Assert.NotNull(noResult);
    }
}
