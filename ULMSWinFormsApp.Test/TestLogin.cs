using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ULMSWinFormsApp.Test
{
    [TestClass]
    public class TestLogin
    {
        // Simulated login validation method (fixes poor structure)
        private bool ValidateLogin(string username, string password)
        {
            return username == "admin" && password == "1234";
        }

        [TestMethod]
        public void Test_ValidLogin()
        {
            bool result = ValidateLogin("admin", "1234");
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void Test_InvalidLogin()
        {
            bool result = ValidateLogin("user", "0000");
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Test_EmptyLogin()
        {
            bool result = ValidateLogin("", "");
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Test_NullLogin()
        {
            bool result = ValidateLogin(null, null);
            Assert.IsFalse(result);
        }
    }
}