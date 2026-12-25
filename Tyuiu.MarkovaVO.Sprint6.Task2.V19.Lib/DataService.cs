using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.MarkovaVO.Sprint6.Task2.V19.Lib
{
    public class DataService : ISprint6Task2V19
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int size = (stopValue - startValue) + 1;
            double[] res = new double[size];
            int index = 0;
            double y;

            for (int x = startValue; x <= stopValue; x++)
            {
                if (1.7 + x == 0)
                {
                    y = 0;
                }
                else
                {
                    y = Math.Sin(x) / (1.7 + x) - Math.Cos(x) * 4 * x - 6;
                }
                y = Math.Round(y, 2);
                res[index] = y;
                index += 1;
            }
            return res;
        }
    }
}
