using AventStack.ExtentReports;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.BiDi.Communication;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;

namespace AutomationFirstFile
{
    [TestClass]
    public class TestExecution : CorePage
    {
        LoginPage loginpage = new LoginPage();
        SearchPage searchpage = new SearchPage();
        SelectPage selectpage = new SelectPage();
        BookingPage bookingpage = new BookingPage();
        LogoutPage logoutpage = new LogoutPage();
        ChangePasswordPage changepasswordpage = new ChangePasswordPage();


        string browser = ConfigReader.Get("AppSettings:Browser");
        string url = ConfigReader.Get("AppSettings:BaseUrl");
        string username = ConfigReader.Get("AppSettings:Username");
        string password = ConfigReader.Get("AppSettings:Password");
        string wrongpassword = ConfigReader.Get("AppSettings:UsernameWrong");
        string wrongusername = ConfigReader.Get("AppSettings:PasswordWrong");

        //public TestContext instance;
        //public TestContext TestContext
        //{
        //    set { instance = value; }
        //    get { return instance; }

        //}
        public TestContext TestContext { get; set; }


        [AssemblyInitialize()]
        public static void AssemblyInit(TestContext context)
        {
            string ResultFile = @"C:\ExtentReports\TestExecLog_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".html";
            CreateReport(ResultFile);
        }

        [AssemblyCleanup()]
        public static void AssemblyCleanup()
        {
            extentReports.Flush();
        }


        [ClassInitialize()]
        public static void ClassInit(TestContext context)
        {
            //we not choose classinitialize for driver because if the test cases is in large number 
            //so its possible the test cases become failed to run beacuse of the fully memory of cache
            //if we built connection of database, its possible to built in the begining of every test case but its too costly
            //so we built here or we can also built dataBAse connection in classInit
            //Also Data base Snapshot / also in Assembly Level

        }

        [ClassCleanup()]
        public static void ClassCleanup()
        {
            //Restore the Data base sanpshot
        }

        [TestInitialize]
        public void TestInitialize()
        {
            CorePage.SeleniumInit(browser); // ← will pick Chrome from appsettings.json
            Test = extentReports.CreateTest(TestContext.TestName);
        }


        [TestCleanup()]
        public void TestCleanup()
        {
            CorePage.driver.Close();
        }



        [TestMethod]
        public void loginWithValidInfo_TC001()
        {

            loginpage.login(url, username, password);
            string actualText = CorePage.driver.FindElement(By.ClassName("welcome_menu")).Text;
            Assert.AreEqual("Welcome to Adactin Group of Hotels", actualText);
        }



        [TestMethod]
        public void loginWithValidInfo_TC002()
        {

            loginpage.login(url, username, password);
            string actualText = CorePage.driver.FindElement(By.ClassName("welcome_menu")).Text;
            Assert.AreEqual("Welcome to Adactin Group of Hotels", actualText);


        }

        [TestMethod]
        public void loginWithInvalidInfo_TC003()
        {
            loginpage.login(url, wrongusername, wrongpassword);
            string actualText = CorePage.driver.FindElement(By.ClassName("auth_error")).Text;
            Assert.AreEqual("Invalid Login details or Your Password might have expired. Click here to reset your password", actualText);

        }

        [TestMethod]
        public void SearchHotel_TC001()
        {
            loginpage.login(url, username, password);
            searchpage.SearchHotel();

        }

        [TestMethod]
        public void SelectHotel_TC001()
        {
            loginpage.login(url, username, password);
            searchpage.SearchHotel();
            selectpage.SelectHotel();

        }

        [TestMethod]
        [TestCategory("BookHotel")]
        public void BookingHotel_TC001()
        {
            loginpage.login(url, username, password);
            searchpage.SearchHotel();
            selectpage.SelectHotel();
            bookingpage.BookingHotel();

        }

        [TestMethod]
        public void Logout_TC001()
        {
            loginpage.login(url, username, password);
            logoutpage.logout();

        }

        [TestMethod]
        public void ChangePassword_TC001()
        {

            loginpage.login(url, username, password);
            changepasswordpage.ChangePassword();

        }
    }
}
