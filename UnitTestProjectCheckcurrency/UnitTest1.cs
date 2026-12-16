using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using AnalaizerClassLibrary;
namespace UnitTestProjectCheckcurrency
{
    [TestClass]
    public class UnitTest1
    {
        public TestContext TestContext { get; set; }

        [DataSource("System.Data.SqlClient", @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Testdb;Integrated Security=True", "Data", DataAccessMethod.Sequential)]
        [TestMethod]
        public void TestMethod1() //Введений вираз містить більше ніж 3 пари дужок
        {
            string a = (string)TestContext.DataRow["exp"];
            bool b = (bool)TestContext.DataRow["res"];
            AnalaizerClass.expression = a;
            bool actual = AnalaizerClass.CheckCurrency();
            Assert.AreEqual (b, actual);
        }

        
    }
}
