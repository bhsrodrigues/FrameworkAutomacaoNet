using System;
using Reqnroll;
using OpenQA.Selenium;
using FrameworkAutomacaoNet.Tests.Support;
using FrameworkAutomacaoNet.Tests.Hooks;
using FrameworkAutomacaoNet.WebDriverUI.PageObjects;

namespace FrameworkAutomacaoNet.StepDefinitions
{
    [Binding]
    public class DemoSauceStepDefinitions
    {
        private readonly IWebDriver _driver;
        private FeatureContext _featureContext;
        private SauceDemoPage demoPage;

        public DemoSauceStepDefinitions(FeatureContext context)
        {
            _featureContext = context;
            _driver = (IWebDriver)_featureContext["driver"];
            demoPage = new SauceDemoPage(_driver);
        }

        [Given("que esteja no site {string}")]
        public void DadoQueEstejaNoSite(string site)
        {
            demoPage.AcessarSite(site);
        }

        [When("informo o usuario {string} e senha {string}")]
        public void QuandoInformoOUsuarioESenha(string xpto0, string p1)
        {
            demoPage.EfetuarLogin(xpto0, p1);
        }

        [Then("sera exibido erro de usuario e senha invalidos")]
        public void EntaoSeraExibidoErroDeUsuarioESenhaInvalidos()
        {
            Console.WriteLine("Teste");
            System.Threading.Thread.Sleep(10000);
            //throw new Exception("Teste Pendente");
        }

        [Given("que esteja em site {string}")]
        public void GivenQueEstejaEmSite(string p0)
        {
            demoPage.AcessarSite(p0);
        }

        [Then("sera exibido erro de usuario bloqueado")]
        public void ThenSeraExibidoErroDeUsuarioBloqueado()
        {
            Console.WriteLine("Teste2");
            System.Threading.Thread.Sleep(10000);
        }

        [Then("login sera realizado com sucesso")]
        public void ThenLoginSeraRealizadoComSucesso()
        {
            Console.WriteLine("Teste3");
            System.Threading.Thread.Sleep(10000);
        }

    }
}
