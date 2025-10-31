using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using System;
using System.IO;

namespace InvoiceManagment
{

    public class CorePage
    {
        public static ExtentReports extentReports;
        public static ExtentTest Test;
        public static ExtentTest Step;

        public static IWebDriver driver;
        public static string dirpath;


        public static IWebDriver SeleniumInit(string browserFromCode = null)
        {
            // pick from code if given, otherwise from appsettings.json
            string browser = browserFromCode ?? ConfigReader.Get("AppSettings:Browser");

            if (browser.Equals("Chrome", StringComparison.OrdinalIgnoreCase))
            {
                var chromeOptions = new ChromeOptions();
                chromeOptions.AddArguments("--start-maximized");
                //chromeOptions.AddArguments("--incognito");
                driver = new ChromeDriver(chromeOptions);
            }
            else if (browser.Equals("Firefox", StringComparison.OrdinalIgnoreCase))
            {
                driver = new FirefoxDriver();
            }
            else if (browser.Equals("Edge", StringComparison.OrdinalIgnoreCase))
            {
                driver = new EdgeDriver();
            }
            else
            {
                throw new ArgumentException($"Unsupported browser: {browser}");
            }

            return driver;
        }

        public void Write(By by, string data)
        {
            try
            {
                driver.FindElement(by).SendKeys(data);
                //TakeScreenshot(Status.Pass, "Entered: " + data);
            }
            catch (Exception ex)
            {
               // TakeScreenshot(Status.Fail, "Failed to enter: " + ex.Message);
               // throw; // ✅ rethrow so test fails properly
            }
        }



        public void Click(By by)
        {
            try
            {
                driver.FindElement(by).Click();
                //TakeScreenshot(Status.Pass, "Clicked successfully");
            }
            catch (Exception ex)
            {
                //TakeScreenshot(Status.Fail, "Failed to click: " + ex.Message);
               // throw; // ✅ important
            }
        }


        public void Clear(By by)
        {
            driver.FindElement(by).Clear();

        }

        public void OpenUrl(String Url)
        {
            driver.Url = Url;

        }

        //public static void CreateReport(string filename)
        //{
        //    extentReports = new ExtentReports();
        //    //dirpath = @filename;

        //    var sparkReporter = new ExtentSparkReporter(@filename);
        //    extentReports.AttachReporter(sparkReporter);
        //}

        //public static void TakeScreenshot(Status status, string stepDetail)
        //{
        //    string path = @"C:\ExtentReports\images\" +DateTime.Now.ToString("yyyyMMddHHmmss") + ".png";
        //    Screenshot screenshot = ((ITakesScreenshot)driver).GetScreenshot();
        //    File.WriteAllBytes(path, screenshot.AsByteArray);

        //    Step.Log(status, stepDetail, MediaEntityBuilder.CreateScreenCaptureFromPath(path).Build());
        //}

        //public static void TakeScreenshot(Status status, string stepDetail)
        //{
        //    string folderPath = @"C:\ExtentReports\images\";
        //    Directory.CreateDirectory(folderPath); // ensures folder exists

        //    string fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + ".png";
        //    string fullPath = Path.Combine(folderPath, fileName);

        //    Screenshot screenshot = ((ITakesScreenshot)driver).GetScreenshot();
        //    File.WriteAllBytes(fullPath, screenshot.AsByteArray); // save screenshot as PNG

        //    // Use relative path for ExtentReports
        //    Step.Log(status, stepDetail,
        //        MediaEntityBuilder.CreateScreenCaptureFromPath("images/" + fileName).Build());
        //}








    }

}
