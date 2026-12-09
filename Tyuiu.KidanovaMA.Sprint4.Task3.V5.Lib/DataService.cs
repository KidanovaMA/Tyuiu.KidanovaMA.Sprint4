using tyuiu.cources.programming.interfaces.Sprint4;

namespace Tyuiu.KidanovaMA.Sprint4.Task3.V5.Lib
{
    public class DataService : ISprint4Task3V5
    {
        public int Calculate(int[,] array)
        {
            int sum = 0;
            for (int i = 0;  i < array.GetLength(0); i++)
            {
                sum += array[i, 0];
            }
            return sum;
        }
    }
}
