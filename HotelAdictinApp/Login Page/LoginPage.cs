using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace AutomationFirstFile
{
    public class LoginPage : CorePage
    {

        By usernameTxt = By.Id("username");
        By passwordTxt = By.Id("password");
        By LoginBtn = By.Id("login");

        public void login(string url, string username, string password)
        {

            //driver.Url = url;

            //driver.FindElement(usernameTxt).SendKeys(username);
            //driver.FindElement(passwordTxt).SendKeys(password);
            //driver.FindElement(LoginBtn).Click();
            Step = Test.CreateNode("login");

            OpenUrl(url);
            Write(usernameTxt, username);
            Write(passwordTxt, password);
            Click(LoginBtn);

        }
    }

}
