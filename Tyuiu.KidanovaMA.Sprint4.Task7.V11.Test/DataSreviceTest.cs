using Tyuiu.KidanovaMA.Sprint4.Task7.V11.Lib;

namespace Tyuiu.KidanovaMA.Sprint4.Task7.V11.Test
{
    [TestClass]
    public sealed class DataSreviceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();
            int n = 4;
            int m = 2;
            int[,] mtrx = new int[n, m];
            string str = "56789012";

            int res = ds.Calculate(n, m, str);
            int wait = 4;

            Assert.AreEqual(wait, res);
        }
    }
}
