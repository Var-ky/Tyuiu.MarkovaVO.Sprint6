using System.Text;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.Ma.rkovaVO.Sprint6.Task5.V20.Lib
{
    public class DataService : ISprint6Task5V20
    {
        public double[] LoadFromDataFile(string path)
        {
            List<double> res = new List<double>();

            using (StreamReader reader = new StreamReader(path))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    double x = Convert.ToDouble(line);

                    if (x % 2 == 0)
                    {
                        res.Add(Math.Round(x, 3));
                    }
                }
            }
            return res.ToArray();
        }
    }
}
