using InvoiceManagment.page;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;

namespace InvoiceManagment.Page
{
    [TestClass]
    public class PlanPage : CorePage
    {
        By CreatePlanBtn = By.CssSelector(".btn.btn-muted.flex.items-center.gap-2");
        By PlanName = By.CssSelector("input[placeholder='e.g., Basic, Pro, Enterprise']");
        By Pricetxt = By.CssSelector("input[placeholder='e.g., 29']");
        By OriginalPricetxt = By.CssSelector("input[placeholder='e.g., 49']");
       // By PlanDuration = By.XPath("//*[@id=\"root\"]/div/div/main/div/div/div[3]/div/div[2]/div[1]/div[3]/select']");
        By FeatureTxt = By.CssSelector("input[placeholder='- 100 Invoices/month\r\n- 50 Customers\r\n- Email Support']");
        By SavePlanBtn = By.CssSelector(".btn.btn-brand.flex.items-center.gap-2");



        public void PlanCreated()
        {
            OpenUrl("https://rapidinvoice.netlify.app/subscriptions");

            Click(CreatePlanBtn);
            Write(PlanName, "Basic");
            Write(Pricetxt, "20");
            Write(OriginalPricetxt, "50");

            Write(FeatureTxt, "- 100 Invoices/");

            Click(SavePlanBtn);
            

        }
    }

}

