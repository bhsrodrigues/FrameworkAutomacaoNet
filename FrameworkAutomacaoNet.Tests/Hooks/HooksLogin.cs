using FrameworkAutomacaoNet.Tests.Support;
using FrameworkAutomacaoNet.WebDriverUIUI.DriverFactory;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Reqnroll;

namespace FrameworkAutomacaoNet.Tests.Hooks
{
    [Binding]
    public class HooksLogin
    {

        private static IWebDriver? _driver = null;

        [BeforeFeature("Login")]
        public static void BeforeLogin(FeatureContext featureContext)
        {

            if (_driver is null)
            {
                
                _driver = new WebDriverFactory().IniciarDriver();
               
            }
            featureContext["driver"] = _driver;

        }

        [AfterFeature("01DemoSauceLogin")]
        public static void AfterLogin(FeatureContext featureContext)
        {

            _driver = (IWebDriver)featureContext["driver"];
            _driver?.Close();
            _driver?.Quit();


        }

    }
}