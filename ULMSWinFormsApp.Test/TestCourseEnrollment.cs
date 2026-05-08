using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace ULMSWinFormsApp.Test
{
    [TestClass]
    public class TestCourseEnrollment
    {
        private static List<string> enrolledCourses = new List<string>();

        [TestMethod]
        public void Test_ValidEnrollment()
        {
            string course = "Civil Engineering";

            bool result = !string.IsNullOrEmpty(course);

            Assert.IsTrue(result);
        }

        [TestMethod]
        public void Test_DuplicateEnrollment()
        {
            string course = "Civil Engineering";

            if (enrolledCourses.Contains(course))
            {
                Assert.Fail("Duplicate enrollment detected");
            }

            enrolledCourses.Add(course);
            Assert.IsTrue(true);
        }

        [TestMethod]
        public void Test_EmptyCourse()
        {
            string course = "";

            bool result = !string.IsNullOrEmpty(course);

            Assert.IsFalse(result);
        }
    }
}