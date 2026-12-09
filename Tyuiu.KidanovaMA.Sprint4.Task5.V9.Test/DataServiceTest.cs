using Tyuiu.KidanovaMA.Sprint4.Task5.V9.Lib;

namespace Tyuiu.KidanovaMA.Sprint4.Task5.V9.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();
            int[,] matrix =
            {
                { 1, -2, 3, 4, -1 },
                { -4, 0, 2, -3, 1 },
                { 0, -1, -2, 3, 0 },
                { 1, 2, 3, 4, -4 },
                { -1, -2, -3, -4, 0 }
            };
            int wait = 10;
            int res = ds.Calculate(matrix);
            Assert.AreEqual(wait, res);
        }
    }
}
