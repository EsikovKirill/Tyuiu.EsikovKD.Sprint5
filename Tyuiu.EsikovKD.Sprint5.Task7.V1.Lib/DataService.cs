using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.EsikovKD.Sprint5.Task7.V1.Lib
{
    public class DataService : ISprint5Task7V1
    {
        public string LoadDataAndSave(string path)
        {
            string[] lines = File.ReadAllLines(path);
            List<string> result = new List<string>();
            for (int i = 0; i < lines.Length; i++)
            {
                string[] words = lines[i].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                List<string> kept = new List<string>();
                for (int j = 0; j < words.Length; j++)
                {
                    bool hasDigit = false;
                    for (int k = 0; k < words[j].Length; k++)
                    {
                        if (char.IsDigit(words[j][k]))
                        {
                            hasDigit = true;
                        }
                    }
                    if (!hasDigit)
                    {
                        kept.Add(words[j]);
                    }
                }
                result.Add(string.Join(" ", kept));
            }
            string res = Path.Combine(Path.GetTempPath(), "OutPutDataFileTask7V1.txt");
            File.WriteAllText(res, string.Join(Environment.NewLine, result));
            return res;
        }
    }
}
