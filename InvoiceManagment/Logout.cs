using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using System;
using System.Security.Policy;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;


namespace InvoiceManagment.page
{
    [TestClass]
    public class Logoutbtn : CorePage
    {        
        By LogoutBtn = By.CssSelector(".btn.btn-brand");
        By ConfirmBtn = By.CssSelector(".btn.btn-brand.flex.items-center.gap-2");

        public void logout() {
            Click(LogoutBtn);
            Click(ConfirmBtn);
        
        }
    }
}
