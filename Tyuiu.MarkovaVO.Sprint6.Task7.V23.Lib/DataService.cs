using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.MarkovaVO.Sprint6.Task7.V23.Lib
{
    public class DataService : ISprint6Task7V23
    {
        public int[,] GetMatrix(string path)
        {
            string[] lines = File.ReadAllLines(path);
            int rows = lines.Length;
            int cols = lines[0].Split(';').Length;

            int[,] matrix = new int[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                string[] parts = lines[i].Split(';');
                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = Convert.ToInt32(parts[j]);
                }
            }

            for (int i = 0; i < rows; i++)
            {
                int lastCol = cols - 1;
                if (matrix[i, lastCol] < 2)
                {
                    matrix[i, lastCol] = 2;
                }
            }

            return matrix; throw new NotImplementedException();
        }
    }
}
