using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.MarkovaVO.Sprint6.Task6.V11.Lib
{
    public class DataServise : ISprint6Task6V11
    {
        public string CollectTextFromFile(string path)
        {
            string result = "";

            using (StreamReader reader = new StreamReader(path))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] words = line.Split(new char[] { ' ' });

                    if (words.Length >= 2)
                    {
                        result = result + words[words.Length - 2] + " ";
                    }
                }
            }

            return result.Trim();
        }
    }
}
