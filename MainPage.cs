using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium;
using System.Threading;


namespace Tests_Signal_UI
{
    public class MainPage: IDisposable
    {
        private IWebDriver _driver;
        private IWebElement listMenu;
        private IWebElement listMain;
        private IWebElement listAnalitics;
        private IWebElement listTechStr;
        private IWebElement listIntegr;
        private IWebElement listReports;
        private IWebElement listReference;


        
        public void prepare() {
          
            Auth_page authpage = new Auth_page();
            authpage.prepare();
            authpage.Auth();
            Thread.Sleep(5000);
            _driver = authpage.getDriver();
            //_driver = new ChromeDriver();
            //_driver.Navigate().GoToUrl("http://194.67.117.170/signal/");
            //_driver.Manage().Window.Maximize();

            Thread.Sleep(2000);
           // listMenu = _driver.FindElement(By.XPath("/html/body/app-root/signal-layout/div/div/mir-main-menu/mir-tfs-menu/div/button"));
            listMain = _driver.FindElement(By.XPath("/html/body/app-root/signal-layout/div/div/mir-main-menu/mir-tfs-menu/div/div[1]/a/span[1]"));
            listMain.Click();
            Thread.Sleep(4000);

            listAnalitics = _driver.FindElement(By.XPath("/html/body/app-root/signal-layout/div/div/mir-main-menu/mir-tfs-menu/div/div[2]/a/span[1]"));
            listAnalitics.Click();
            Thread.Sleep(4000);

            listTechStr = _driver.FindElement(By.XPath("/html/body/app-root/signal-layout/div/div/mir-main-menu/mir-tfs-menu/div/div[3]/a/span[1]"));
            listTechStr.Click();
            Thread.Sleep(4000);

            listIntegr = _driver.FindElement(By.XPath("/html/body/app-root/signal-layout/div/div/mir-main-menu/mir-tfs-menu/div/div[4]/a/span[1]"));
            listIntegr.Click();
            Thread.Sleep(4000);

            listReports = _driver.FindElement(By.XPath("/html/body/app-root/signal-layout/div/div/mir-main-menu/mir-tfs-menu/div/div[5]/a/span[1]"));
            listReports.Click();
            Thread.Sleep(4000);

            listReference = _driver.FindElement(By.XPath("/html/body/app-root/signal-layout/div/div/mir-main-menu/mir-tfs-menu/div/div[6]/a/span[1]"));
            listReference.Click();
            Thread.Sleep(4000);
            //authpage.getDriver().Manage().Window.Maximize();
        }

        [Fact]
        public void TestMainMenu() {
            prepare();
            Thread.Sleep(2000);
            listMain.Click();
            listAnalitics.Click();

        
        }

        
        
        public void Dispose()
        {
            _driver.Quit();
            _driver.Dispose();
        }
    }
}
