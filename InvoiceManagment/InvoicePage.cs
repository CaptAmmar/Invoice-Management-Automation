using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Security.Policy;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;


namespace InvoiceManagment.page
{
    [TestClass]
    public class InvoicePage : CorePage
    {
        // By SideCustomerPress = By.CssSelector(".sidebar-item.sidebar-item-active");
        By Addinvoices = By.CssSelector(".btn.btn-muted.flex.items-center.gap-2");
        By DueDate = By.XPath("//*[@id=\"root\"]/div/div/main/div/div/div[2]/div[1]/div[2]/div/div[2]/input");
        By POnum = By.CssSelector("//*[@id=\"root\"]/div/div/main/div/div/div[2]/div[1]/div[2]/div/div[3]/input");
        By statusDropdown = By.XPath("//select[@class='select mt-5']");
        By customerDropdown = By.XPath("//span[text()='Select a customer']");
        By customerOption = By.XPath("//*[@id=\"root\"]/div/div/main/div/div/div[2]/div[2]/div[1]/div/div/div[2]/button[1]/div[2]/div[2]");
        By QtySelect = By.XPath("//*[@id=\"root\"]/div/div/main/div/div/div[2]/div[4]/div/div/div[2]/div/div[2]/div/input");
        By RateSelect = By.XPath("//*[@id=\"root\"]/div/div/main/div/div/div[2]/div[4]/div/div/div[2]/div/div[3]/div/input");
        By TaxSelect = By.XPath("//*[@id=\"root\"]/div/div/main/div/div/div[2]/div[5]/div[2]/div[2]/div/div/input");
        By SelectInvoice = By.CssSelector(".btn.btn-brand.flex.items-center.gap-2");

        //Edit The Existing Invoices
        By EditButton = By.XPath("//*[@id=\"root\"]/div/div/main/div/div/div[4]/div[1]/table/tbody/tr[1]/td[5]/div/button[1]/svg/path[2]");







        public void addinvoice() {

            OpenUrl("https://rapidinvoice.netlify.app/invoices");
            //Click(SideCustomerPress);

            Click(Addinvoices);

            IWebElement dueDateField = driver.FindElement(DueDate);
            dueDateField.Clear();
            dueDateField.SendKeys("11/11/2025");
            dueDateField.SendKeys(Keys.Tab);
            
            Write(POnum, "2375462754");
            
            IWebElement dropdownElement = driver.FindElement(statusDropdown);
            SelectElement select = new SelectElement(dropdownElement);
            select.SelectByText("Paid");
            
            Click(customerDropdown);
            Click(customerOption);
            
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            IWebElement qtyInput = wait.Until(driver => driver.FindElement(QtySelect));
            qtyInput.Clear();
            qtyInput.SendKeys("5");
            
            WebDriverWait waits = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            IWebElement rateInput = wait.Until(driver => driver.FindElement(RateSelect));
            rateInput.Clear();
            rateInput.SendKeys("10");
            
            WebDriverWait waitss = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            IWebElement taxinput = wait.Until(driver => driver.FindElement(TaxSelect));
            taxinput.Clear();
            taxinput.SendKeys("5");
            
            Click(SelectInvoice);
            System.Threading.Thread.Sleep(4000);
        }

        //public void EditInvoice() {

        //    OpenUrl("https://rapidinvoice.netlify.app/invoices");
        //    System.Threading.Thread.Sleep(6000);
        //    string customerName = "Ahsan Ali Khan";
        //    By editButton = By.XPath($"//tr[td[contains(text(), '{customerName}')]]//button[1]");
        //    driver.FindElement(editButton).Click();


        //}
    }
}
