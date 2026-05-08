using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ULMSWinFormsApp.Test
{
    [TestClass]
    public class TestMarksCapture
    {
        [TestMethod]
        public void Test_ValidMarks()
        {
            double m1 = 70, m2 = 80, m3 = 90;

            double average = (m1 + m2 + m3) / 3;

            Assert.AreEqual(80, average);
        }

        [TestMethod]
        public void Test_BoundaryMarks()
        {
            double m1 = 50, m2 = 50, m3 = 50;

            double average = (m1 + m2 + m3) / 3;

            Assert.IsTrue(average >= 50);
        }

        [TestMethod]
        public void Test_NegativeMarks()
        {
            double m1 = -10;

            bool valid = m1 >= 0;

            Assert.IsFalse(valid);
        }
    }
}