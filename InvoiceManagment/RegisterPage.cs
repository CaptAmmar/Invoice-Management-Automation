using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using System;

namespace InvoiceManagment.page
{
    [TestClass]
    public class RegisterPage : CorePage
    {
        By BusinessName = By.CssSelector("input[placeholder='Your Company Inc.']");
        By FullName = By.CssSelector("input[placeholder='John Doe']");
        By Email = By.CssSelector("input[placeholder='your@email.com']");
        By Password = By.CssSelector("input[placeholder='••••••••']");
        By SelectCountry = By.CssSelector(".flex.items-center.gap-3.flex-1.min-w-0");
        By TypeCountry = By.CssSelector(".w-full.px-3.py-2.text-sm.bg-slate-900.border.border-slate-600.rounded-lg.focus\\:outline-none.focus\\:ring-2.focus\\:ring-blue-500.text-white");
        By PhoneNum = By.CssSelector("input[placeholder='+1 (555) 123-4567']");
        By BusinessCategory = By.CssSelector("input[placeholder='e.g., Technology']");
        By Address = By.CssSelector("input[placeholder='123 Main St, Anytown']");
        By CreateAccountBtn = By.CssSelector(".btn.btn-brand.w-full.flex.items-center.gap-2");



        public void Register(string url, string email, string password)
        {
            // Navigate to registration page
            OpenUrl(url);

            // Fill in the registration form
            Write(BusinessName, "TechNova Solutions");
            Write(FullName, "John Doe");
            Write(Email, "jekapik789@dwakm.com");
            Write(Password, "user123");

            Click(SelectCountry);
            Write(TypeCountry, "Andorra");
            driver.FindElement(TypeCountry).SendKeys(Keys.Enter);


            Write(PhoneNum, "+1 555 123 4567");
            Write(BusinessCategory, "Software Development");
            Write(Address, "123 Silicon Street, San Francisco, CA");

            Click(CreateAccountBtn);
            System.Threading.Thread.Sleep(5000); // Wait 2 seconds

        }
    }
}
