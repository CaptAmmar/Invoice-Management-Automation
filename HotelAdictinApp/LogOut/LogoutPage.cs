using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace AutomationFirstFile
{
    public class LogoutPage : CorePage
    {

        By LogoutBtn = By.LinkText("Logout");
        By ClickForagainlogin = By.LinkText("Click here to login again");

        public void logout()
        {

            //driver.FindElement(LogoutBtn).Click();
            //driver.FindElement(ClickForagainlogin).Click();

            Step = Test.CreateNode("logout"); 

            Click(LogoutBtn);
            Click(ClickForagainlogin);


        }
    }

}
