using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using System;
using System.Security.Policy;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;


namespace InvoiceManagment.page
{
    [TestClass]
    public class CustomerPage : CorePage
    {        
        //By SideCustomerPress = By.CssSelector(".sidebar-item.sidebar-item-active");
        By AddCustomer = By.CssSelector(".btn.btn-muted.flex.items-center.gap-2");
        By FullName = By.CssSelector("input[placeholder='e.g., John Doe']");
        By Email = By.CssSelector("input[placeholder='e.g., john.doe@example.com");
        By Phonenum = By.CssSelector("input[placeholder='e.g., +1 123 456 7890");
        By Address = By.CssSelector("input[placeholder='123 Main St, Anytown, USA");
        By SaveCustBtn = By.CssSelector(".btn.btn-brand.flex.items-center.gap-2");

        By Editicon = By.CssSelector(".lucide.lucide-square-pen");
        By EditPhoneNum = By.CssSelector("input[placeholder='e.g., +1 123 456 7890");
        By updateBtn = By.CssSelector(".btn.btn-brand.flex.items-center gap-2");

        public void addCustomer() {

            OpenUrl("https://rapidinvoice.netlify.app/customers");
            //Click(SideCustomerPress);
            Click(AddCustomer);
            Write(FullName, "Saad Ali");
            Write(Email, "abcd@gmail.com");
            Write(Phonenum, "3647674942347t127");
            Write(Address, "rfyvwyvccecy4vavegvce");
            Click(SaveCustBtn);        
        }

        public void editcustomer() {
            OpenUrl("https://rapidinvoice.netlify.app/customers");
            Click(Editicon);
            System.Threading.Thread.Sleep(4000);
            Write(EditPhoneNum, "2348763726");
            System.Threading.Thread.Sleep(4000);
            Click(updateBtn);

        
        }
    }
}
