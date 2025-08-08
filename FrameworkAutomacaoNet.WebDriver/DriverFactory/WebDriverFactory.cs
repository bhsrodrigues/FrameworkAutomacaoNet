using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FrameworkAutomacaoNet.WebDriverUIUI.DriverFactory
{
    public class WebDriverFactory
    {
        string teste = "chrome";
        public IWebDriver Chrome()
        {
            var pathDriver = System.IO.Path.GetFullPath(@"D:\Github\FrameworkAutomacaoNetV2\FrameworkAutomacaoNetV\FrameworkAutomacaoNet.WebDriver\Drivers");
            ChromeOptions options = new ChromeOptions();
            options.BinaryLocation = "D:\\Github\\FrameworkAutomacaoNetV2\\FrameworkAutomacaoNetV\\FrameworkAutomacaoNet.WebDriver\\Drivers\\chrome\\chrome.exe";
            return new ChromeDriver(pathDriver, options);
        }

        public IWebDriver Firefox()
        {
            return new FirefoxDriver();
        }

        public IWebDriver Edge()
        {
            return new EdgeDriver();
        }

        public IWebDriver IniciarDriver()
        {
            return teste switch
            {

                "edge" => Edge(),
                "firefox" => Firefox(),
                _ => Chrome()

            };
        }

    }
}
