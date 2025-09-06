using OpenQA.Selenium;

public class WikipediaHomePage
{
    private readonly IWebDriver _driver;
    public WikipediaHomePage(IWebDriver driver) => _driver = driver;

    private IWebElement SearchInput => _driver.FindElement(By.Id("searchInput"));

    public void Open() => _driver.Navigate().GoToUrl("https://www.wikipedia.org/");

    public void Search(string term)
    {
        SearchInput.Clear();
        SearchInput.SendKeys(term);
        SearchInput.Submit();
    }
}
