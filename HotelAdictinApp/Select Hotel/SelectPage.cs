using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomationFirstFile
{
    public class SelectPage : CorePage
    {
        By RadioBtn = By.Name("radiobutton_0");
        By ContinueBtn = By.Id("continue");
        By CancleBtn = By.Id("cancel");

        public void SelectHotel()
        {
            //driver.FindElement(RadioBtn).Click();
            //driver.FindElement(ContinueBtn).Click();
            Step = Test.CreateNode("SelectHotel");
            Click(RadioBtn);
            Click(ContinueBtn);
        }


    }

}
