using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace AutomationFirstFile
{
    public class ChangePasswordPage : CorePage
    {

        By ChangePass = By.LinkText("Change Password");
        By CurrentPass = By.Id("current_pass");
        By NewPass = By.Id("new_password");
        By ConfirmPass = By.Id("re_password");
        By SubmitBtn = By.Id("Submit");


        public void ChangePassword()
        {

            //driver.FindElement(ChangePass).Click();
            //driver.FindElement(CurrentPass).SendKeys("defaultTester");
            //driver.FindElement(NewPass).SendKeys("defaultTester");
            //driver.FindElement(ConfirmPass).SendKeys("defaultTester");
            //driver.FindElement(SubmitBtn).Click();

            Step = Test.CreateNode("ChangePassword");

            Click(ChangePass);
            Write(CurrentPass, "defaultTester");
            Write(ConfirmPass, "defaultTester");
            Write(NewPass, "defaultTester");
            Click(SubmitBtn);




        }
    }

}
