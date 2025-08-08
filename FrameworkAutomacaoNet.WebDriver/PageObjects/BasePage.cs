using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Internal;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace FrameworkAutomacaoNet.WebDriverUI.PageObjects
{
    public class BasePage
    {

        protected IWebDriver _driver;
        WebDriverWait _wait;
      
        public BasePage(IWebDriver driver) {
            _driver = driver;
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
        }

        public void AcessarSite(string url) => _driver.Navigate().GoToUrl(url);

        //Elemento visível
        public IWebElement EsperaElementoVisivel(By localizador)
        {
            return _wait.Until(driver =>
            {
                var elemento = driver.FindElement(localizador);
                return elemento.Displayed ? elemento :
                    throw new NoSuchElementException("Elemento não é visível");
            });
        }
            

        //Elemento existe
        public void EsperaExistenciaDoElemento(By localizador)
        {
            try
            {
                _wait.Until(p => p.FindElement(localizador).Displayed);
            }
            catch(NoSuchElementException)
            {
                throw new NoSuchElementException("Elemento não encontrado");
            }
            
        }

        //Elemento clicável
        public IWebElement EsperaElementoClicavel(By localizador)
        {
            try
            {
                return _wait.Until(p =>
                {
                    var elemento = p.FindElement(localizador);
                    return (elemento.Displayed && elemento.Enabled) ? elemento : null;
                });
            }
            catch (NoSuchElementException)
            {
                throw new NoSuchElementException("Elemento não encontrado");

            }
            catch (ElementNotInteractableException)
            {
                throw new ElementNotInteractableException("Elemento não interativo");
            }
            
        }

        //Mudança de estado para elemento não clicável
        public bool EsperaElementoNaoClicavel(IWebElement element)
        {
            try
            {
                _wait.Until(p => !element.Displayed && !element.Enabled);

                return true;
            }catch(ElementNotInteractableException)
            {
                return false;
            }
        }

        //Retorna lista de elementos
        public List<IWebElement> EsperaListaElementosVisiveis(By localizador)
        {
            return _wait.Until(p => p.FindElements(localizador).ToList().Count > 0 ? 
                p.FindElements(localizador).ToList() : throw new NoSuchElementException("Nenhum elemento encontrao para objeto solicitado"));
        }

        public void Clicar(WebElement elemento)
        {
            elemento.Click();
        }
    }
}
