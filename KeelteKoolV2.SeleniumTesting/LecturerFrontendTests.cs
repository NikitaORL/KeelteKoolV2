using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using Xunit;

namespace KeelteKoolV2.SeleniumTesting
{
    [TestCaseOrderer("KeelteKoolV2.SeleniumTesting.PriorityOrderer", "KeelteKoolV2.SeleniumTesting")]
    public class LecturerFrontendTests
    {
        private const string Url = "https://localhost:7191/Lecturers";
        private static readonly string Name = "Test-" + Guid.NewGuid().ToString("N");

        private static IWebDriver Open()
        {
            var options = new FirefoxOptions { AcceptInsecureCertificates = true };
            var driver = new FirefoxDriver(options);
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
            driver.Navigate().GoToUrl(Url);
            return driver;
        }

        private static IWebElement? FindRow(IWebDriver driver, string name)
        {
            return driver.FindElements(By.CssSelector("table tbody tr"))
                .FirstOrDefault(row => row.FindElements(By.TagName("td")).FirstOrDefault()?.Text == name);
        }

        private static IWebElement Row(IWebDriver driver, string name)
        {
            return FindRow(driver, name) ?? throw new InvalidOperationException("Õppejõudu ei leitud: " + name);
        }

        private static void Fill(IWebDriver driver, string name, string lastName, string qualification)
        {
            foreach (var field in new[] { ("FirstName", name), ("LastName", lastName), ("Qualifications", qualification) })
            {
                var input = driver.FindElement(By.Id(field.Item1));
                input.Clear();
                input.SendKeys(field.Item2);
            }
        }

        private static void Submit(IWebDriver driver)
        {
            driver.FindElement(By.CssSelector("button[type='submit']")).Click();
        }

        private static void CheckRow(IWebDriver driver, string name, string lastName, string qualification)
        {
            var cells = Row(driver, name).FindElements(By.TagName("td"));
            Assert.Equal(name, cells[0].Text);
            Assert.Equal(lastName, cells[1].Text);
            Assert.Equal(qualification, cells[2].Text);
        }

        /// <summary>
        /// Test loob uue õppejõu ja kontrollib tema andmeid nimekirjas.
        /// </summary>
        [Fact]
        [Order(1)]
        public void CreateLecturer_ShowsCorrectData()
        {
            using var driver = Open();
            driver.FindElement(By.LinkText("Lisa uus õppejõud")).Click();
            Fill(driver, Name, "Tamm", "Inglise keel");
            Submit(driver);
            CheckRow(driver, Name, "Tamm", "Inglise keel");
        }

        /// <summary>
        /// Test kontrollib loodud õppejõu andmeid kustutamise kinnitamise lehel.
        /// </summary>
        [Fact]
        [Order(2)]
        public void ReadLecturer_ShowsCorrectData()
        {
            using var driver = Open();
            Row(driver, Name).FindElement(By.LinkText("Kustuta")).Click();
            var values = driver.FindElements(By.CssSelector("dl dd"));
            Assert.Equal(Name, values[0].Text);
            Assert.Equal("Tamm", values[1].Text);
            Assert.Equal("Inglise keel", values[2].Text);
        }

        /// <summary>
        /// Test muudab sama õppejõu andmeid ja kontrollib tulemust nimekirjas.
        /// </summary>
        [Fact]
        [Order(3)]
        public void UpdateLecturer_ShowsUpdatedData()
        {
            using var driver = Open();
            Row(driver, Name).FindElement(By.LinkText("Muuda")).Click();
            Fill(driver, Name, "Kask", "Eesti keel");
            Submit(driver);
            CheckRow(driver, Name, "Kask", "Eesti keel");
        }

        /// <summary>
        /// Test kustutab sama õppejõu ja kontrollib, et teda enam nimekirjas ei ole.
        /// </summary>
        [Fact]
        [Order(8)]
        public void DeleteLecturer_RemovesRecord()
        {
            using var driver = Open();
            Row(driver, Name).FindElement(By.LinkText("Kustuta")).Click();
            Submit(driver);
            Assert.Contains("Õppejõud", driver.FindElement(By.CssSelector(".h1")).Text);
            Assert.Null(FindRow(driver, Name));
        }
        /// <summary>
        /// Test kontrollib, et muutmisvormil kuvatakse salvestatud andmed.
        /// </summary>
        [Fact]
        [Order(4)]
        public void EditForm_ContainsSavedData()
        {
            using var driver = Open();
            Row(driver, Name).FindElement(By.LinkText("Muuda")).Click();
            Assert.Equal(Name, driver.FindElement(By.Id("FirstName")).GetAttribute("value"));
            Assert.Equal("Kask", driver.FindElement(By.Id("LastName")).GetAttribute("value"));
            Assert.Equal("Eesti keel", driver.FindElement(By.Id("Qualifications")).GetAttribute("value"));
        }

        /// <summary>
        /// Test kontrollib, et muutmise katkestamisel jäävad vanad andmed alles.
        /// </summary>
        [Fact]
        [Order(5)]
        public void CancelEdit_KeepsSavedData()
        {
            using var driver = Open();
            Row(driver, Name).FindElement(By.LinkText("Muuda")).Click();
            Fill(driver, Name, "Mets", "Saksa keel");
            driver.FindElement(By.LinkText("Tagasi")).Click();
            CheckRow(driver, Name, "Kask", "Eesti keel");
        }

        /// <summary>
        /// Test kontrollib, et kustutamise katkestamisel jääb õppejõud nimekirja.
        /// </summary>
        [Fact]
        [Order(6)]
        public void CancelDelete_KeepsLecturer()
        {
            using var driver = Open();
            Row(driver, Name).FindElement(By.LinkText("Kustuta")).Click();
            driver.FindElement(By.LinkText("Tagasi")).Click();
            CheckRow(driver, Name, "Kask", "Eesti keel");
        }

        /// <summary>
        /// Test kontrollib, et puuduva perekonnanimega õppejõudu ei salvestata.
        /// </summary>
        [Fact]
        [Order(7)]
        public void CreateWithoutLastName_DoesNotSave()
        {
            using var driver = Open();
            var invalidName = "Test-" + Guid.NewGuid().ToString("N");
            driver.FindElement(By.LinkText("Lisa uus õppejõud")).Click();
            Fill(driver, invalidName, "", "Inglise keel");
            Submit(driver);
            Assert.Equal("Lisa uus õppejõud", driver.FindElement(By.TagName("h1")).Text);
            driver.Navigate().GoToUrl(Url);
            Assert.Null(FindRow(driver, invalidName));
        }

    }
}
