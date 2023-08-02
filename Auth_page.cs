using System;
using Xunit;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium;
using System.Threading;

namespace Tests_Signal_UI
{
    public class Auth_page : IDisposable
    {
        private IWebDriver _driver;
        private IWebElement name;
        private IWebElement Pass;
        private IWebElement BtnEnter;
        private IWebElement BtnExit;
        public void Dispose()
        {
           _driver.Quit();
           _driver.Dispose();
        }
        public void prepare() {
            _driver = new ChromeDriver();
            _driver.Navigate().GoToUrl("http://194.67.117.170/signal/auth");
            _driver.Manage().Window.Maximize();

             name = _driver.FindElement(By.XPath("/html/body/app-root/signal-login/div/form/mir-field[1]/div/div/mir-input/mir-field/div/div/div/input"));
             Pass = _driver.FindElement(By.XPath("/html/body/app-root/signal-login/div/form/mir-field[2]/div/div/mir-input/mir-field/div/div/div/input"));
             BtnEnter = _driver.FindElement(By.XPath("/html/body/app-root/signal-login/div/form/div/mir-button/div/button/span[1]/div/div"));
        }
        public IWebDriver getDriver() {
            return _driver;
        }


        public void Auth()
        {
            name.SendKeys("admin");

            Pass.SendKeys("record73\\per");

            BtnEnter.Click();
        }

        [Fact]
        public void Test_Enter_Valid()
        {
            prepare();

            Auth();
           
           
            Thread.Sleep(5000);

        }

        [Fact]

        public void Test_Exit() {
            prepare();
            Test_Enter_Valid();

            BtnExit = _driver.FindElement(By.XPath("/html/body/app-root/signal-layout/div/signal-page-toolbar/mat-toolbar/div[2]/button"));
            BtnExit.Click();

        }
    }
}
