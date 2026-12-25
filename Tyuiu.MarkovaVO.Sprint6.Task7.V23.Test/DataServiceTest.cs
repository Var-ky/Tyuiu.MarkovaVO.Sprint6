using Tyuiu.MarkovaVO.Sprint6.Task7.V23.Lib;

namespace Tyuiu.MarkovaVO.Sprint6.Task7.V23.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            string path = @"C:\DataServiceSprint6\InPutDataFileTask7V23.csv";
            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            bool wait = true;
            Assert.AreEqual(wait, fileExists);
        }
    }
}
