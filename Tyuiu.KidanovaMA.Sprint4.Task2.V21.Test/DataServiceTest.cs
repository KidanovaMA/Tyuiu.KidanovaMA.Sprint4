using Tyuiu.KidanovaMA.Sprint4.Task2.V21.Lib;

namespace Tyuiu.KidanovaMA.Sprint4.Task2.V21.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();
            int[] array = { 2, 4, 6, 1, 3, 5, 7, 2, 1, 1, 1, 1, 1, 1, 1 };
            int res = ds.Calculate(array);
            int wait = 96;

            Assert.AreEqual(wait, res);
        }
    }
}
