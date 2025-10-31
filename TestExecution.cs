using AventStack.ExtentReports;
using InvoiceManagment.page;
using InvoiceManagment.Page;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.BiDi.Communication;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace InvoiceManagment
{
    [TestClass]
    public class TestExecution : CorePage
    {
        LoginPage loginpage = new LoginPage();

        string browser = ConfigReader.Get("AppSettings:Browser");
        string url = ConfigReader.Get("AppSettings:BaseUrl");
        string email = ConfigReader.Get("AppSettings:Email");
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
           // string ResultFile = @"C:\ExtentReports\TestExecLog_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".html";
            //CreateReport(ResultFile);
        }

        [AssemblyCleanup()]
        public static void AssemblyCleanup()
        {
            //extentReports.Flush();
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
           // Test = extentReports.CreateTest(TestContext.TestName);
        }


        [TestCleanup()]
        public void TestCleanup()
        {
            CorePage.driver.Close();
        }



        [TestMethod]
        public void loginWithValidInfo_TC001()
        {           
            loginpage.login(url, email, password);

        }

        [TestMethod]
        public void RegisterAccount_TC002() {

            RegisterPage registerAccount = new RegisterPage();
            registerAccount.Register("https://rapidinvoice.netlify.app/signup", email, password);
        }

        [TestMethod]
        public void Logout_TC003() {

            
            loginpage.login(url, email, password);
            Logoutbtn logout = new Logoutbtn();
            logout.logout();

        }

        [TestMethod]
        public void CustomerPage_TC004()
        {
            loginWithValidInfo_TC001();
            CustomerPage customers = new CustomerPage();
            customers.addCustomer();

        }

        [TestMethod]

        public void CustomerPageEdit_TC005() {
            loginWithValidInfo_TC001();
            CustomerPage customers = new CustomerPage();
            customers.editcustomer();
        }

        [TestMethod]
        public void CreateInvoicePage_TC006()
        {
            loginWithValidInfo_TC001();
            InvoicePage customers = new InvoicePage();
            customers.addinvoice();
        }

        [TestMethod]
        public void PlanPage_TC007()
        {
            loginWithValidInfo_TC001();
            PlanPage plan = new PlanPage();
            plan.PlanCreated();
        }

    }
}
