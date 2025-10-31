using InvoiceManagment.page;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;

namespace InvoiceManagment.Page
{
    [TestClass]
    public class LoginPage : CorePage
    {
        By emailTxt = By.Id("email");
        By passwordTxt = By.Id("password");
        By rememberbox = By.Id("remember");
        By LoginBtn = By.CssSelector(".btn.btn-brand.w-full.cursor-pointer.flex.items-center.gap-2");

        public void login(string url, string email, string password)
        {
            OpenUrl(url);
            //driver.Manage().Cookies.DeleteAllCookies();
            //driver.Navigate().Refresh(); // optional, to apply the change
            Write(emailTxt, email);
            Write(passwordTxt, password);
            Click(rememberbox);
            Click(LoginBtn);
            System.Threading.Thread.Sleep(5000);
            

        }
    }

}

