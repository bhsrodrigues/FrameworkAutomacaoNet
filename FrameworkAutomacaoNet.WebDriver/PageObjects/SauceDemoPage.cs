using NUnit.Framework;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FrameworkAutomacaoNet.WebDriverUI.PageObjects
{
    public class SauceDemoPage : BasePage
    {
        public SauceDemoPage(IWebDriver driver) : base(driver) { }

        private IWebElement CampoUsuario()
        {
            return EsperaElementoVisivel(By.Id("user-name"));
        }

        private IWebElement CampoSenha()
        {
            return _driver.FindElement(By.Id("password"));
        }

        private IWebElement BotaoEntrar()
        {
            return _driver.FindElement(By.Id("login-button"));
        }

        private IWebElement MensagemErro()
        {
            return EsperaElementoClicavel(By.XPath("//h3[@data-test='error']"));
        }
        private IWebElement BotaoErro()
        {
            return EsperaElementoClicavel(By.XPath("//button[@data-test='error-button']"));
        }

        public void EfetuarLogin(string usuario, string senha)
        {
            CampoUsuario().SendKeys(usuario);
            CampoSenha().SendKeys(senha);
            BotaoEntrar().Click();
        }

        public void LimparCampos()
        {
            CampoUsuario().Clear();
            CampoSenha().Clear();
            BotaoErro().Click();
        }

        public void ValidarMensagemErro(string mensagem)
        {
            Assert.That(MensagemErro().Text.ToLower().Trim(),
                Is.EqualTo(mensagem.ToLower().Trim()));
        }
    }
}
