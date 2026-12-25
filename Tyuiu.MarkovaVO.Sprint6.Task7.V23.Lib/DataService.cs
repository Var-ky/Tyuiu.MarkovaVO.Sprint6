using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.MarkovaVO.Sprint6.Task7.V23.Lib
{
    public class DataService : ISprint6Task6V23
    {
        public string CollectTextFromFile(string path)
        {
                string[] lines = File.ReadAllLines(path);
                string result = "";

                for (int i = 0; i < lines.Length; i++)
                {
                    string[] parts = lines[i].Split(';');

                    int lastIndex = parts.Length - 1;
                    int val = Convert.ToInt32(parts[lastIndex]);

                    if (val < 2)
                    {
                        parts[lastIndex] = "2";
                    }

                    result = result + string.Join(";", parts) + Environment.NewLine;
                }

                return result;
        }
    }
}
