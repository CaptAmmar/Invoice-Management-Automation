using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomationFirstFile
{
    public class SearchPage : CorePage
    {
        By LocationDropdown = By.Id("location");
        By HotelsDropdown = By.Id("hotels");
        By RoomTypeDropdown = By.Id("room_type");
        By NoOfRoomDropdown = By.Id("room_nos");
        By CheckInDateDropdown = By.Id("datepick_in");
        By CheckOutDateDropdown = By.Id("datepick_out");
        By AdultsPerRoomDropdown = By.Id("adult_room");
        By ChildrenPerRoomDropdown = By.Id("child_room");
        By SearchBtn = By.Id("Submit");
        By ResetBtn = By.Id("Reset");

        public void SearchHotel()
        {
            //driver.FindElement(LocationDropdown).SendKeys("Sydney");
            //driver.FindElement(HotelsDropdown).SendKeys("Hotel Harvey");
            //driver.FindElement(RoomTypeDropdown).SendKeys("Standard");
            //driver.FindElement(NoOfRoomDropdown).SendKeys("2 - Two");
            //driver.FindElement(CheckInDateDropdown).SendKeys("14/08/2025");
            //driver.FindElement(CheckOutDateDropdown).SendKeys("15/08/2025");
            //driver.FindElement(AdultsPerRoomDropdown).SendKeys("1 - One");
            //driver.FindElement(ChildrenPerRoomDropdown).SendKeys("3 - Three");
            //driver.FindElement(SearchBtn).Click();

            Step = Test.CreateNode("SearchHotel");

            Write(LocationDropdown, "Sydney");
            Write(HotelsDropdown, "Hotel Harvey");
            Write(RoomTypeDropdown, "Standard");
            Write(NoOfRoomDropdown, "2 - Two");
            Write(CheckInDateDropdown, "14/08/2025");
            Write(CheckOutDateDropdown, "15/08/2025");
            Write(AdultsPerRoomDropdown, "1 - One");
            Write(ChildrenPerRoomDropdown, "3 - Three");
            Click(SearchBtn);


        }

        }

}
