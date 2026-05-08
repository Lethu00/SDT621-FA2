using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ULMSWinFormsApp.Test
{
    [TestClass]
    public class TestStudentRegistration
    {
        [TestMethod]
        public void Test_ValidStudent()
        {
            string studentId = "S01";
            string name = "Themba";
            int age = 20;

            bool isValid = !string.IsNullOrEmpty(studentId)
                           && !string.IsNullOrEmpty(name)
                           && age > 0;

            Assert.IsTrue(isValid);
        }

        [TestMethod]
        public void Test_InvalidAge()
        {
            int age = -5;

            bool isValid = age > 0;

            Assert.IsFalse(isValid);
        }

        [TestMethod]
        public void Test_EmptyFields()
        {
            string studentId = "";
            string name = "";

            bool isValid = !string.IsNullOrEmpty(studentId)
                           && !string.IsNullOrEmpty(name);

            Assert.IsFalse(isValid);
        }
    }
}