using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.MarkovaVO.Sprint6.Task4.V4.Lib
{
    public class DataService : ISprint6Task4V4
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int size = (stopValue - startValue) + 1;
            double[] res = new double[size];
            int index = 0;
            double y;

            for (int x = startValue; x <= stopValue; x++)
            {
                if (Math.Cos(x) + x == 0)
                {
                    y = 0;
                }
                else
                {
                    y = (2 * x + 6) / (Math.Cos(x) + x) - 3;
                }
                y = Math.Round(y, 2);
                res[index] = y;
                index += 1;
            }
            return res;
        }
    }
}
