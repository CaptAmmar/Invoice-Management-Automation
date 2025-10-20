using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomationFirstFile
{
    public class BookingPage : CorePage
    {

        By FirstName = By.Id("first_name");
        By LastName = By.Id("last_name");
        By BillingAddress = By.Id("address");
        By CreditCardNo = By.Id("cc_num");
        By CreditCardDropDown = By.Id("cc_type");
        By ExpiryDateDropDown = By.Id("cc_exp_month");
        By ExpiryYearDropDown = By.Id("cc_exp_year");
        By CVVNo = By.Id("cc_cvv");
        By BookNowBtn = By.Id("book_now");
        By CancelBtn = By.Id("cancel");


        public void BookingHotel()
        {
            //driver.FindElement(FirstName).SendKeys("default");
            //driver.FindElement(LastName).SendKeys("Tester");
            //driver.FindElement(BillingAddress).SendKeys("R345 DHA karachi");
            //driver.FindElement(CreditCardNo).SendKeys("987654321123456789");
            //driver.FindElement(CreditCardDropDown).SendKeys("VISA");
            //driver.FindElement(ExpiryDateDropDown).SendKeys("August");
            //driver.FindElement(ExpiryYearDropDown).SendKeys("2025");
            //driver.FindElement(CVVNo).SendKeys("3456");
            //driver.FindElement(BookNowBtn).Click();

            Step = Test.CreateNode("BookingHotel");

            Write(FirstName, "default");
            Write(LastName, "Tester");
            Write(BillingAddress, "R345 DHA karachi");
            Write(CreditCardNo, "987654321123456789");
            Write(CreditCardDropDown, "VISA");
            Write(ExpiryDateDropDown, "August");
            Write(ExpiryYearDropDown, "2025");
            Write(CVVNo, "3456");
            Click(BookNowBtn);
           
        
        }

        }

}
