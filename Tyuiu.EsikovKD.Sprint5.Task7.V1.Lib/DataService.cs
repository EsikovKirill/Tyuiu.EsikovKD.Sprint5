using tyuiu.cources.programming.interfaces.Sprint5;
using System.Text;

namespace Tyuiu.EsikovKD.Sprint5.Task7.V1.Lib
{
    public class DataService : ISprint5Task7V1
    {
        public string LoadDataAndSave(string path)
        {
            string text = File.ReadAllText(path);
            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < text.Length; i++)
            {
                if (!char.IsDigit(text[i]))
                {
                    builder.Append(text[i]);
                }
            }
            string res = Path.Combine(Path.GetTempPath(), "OutPutDataFileTask7V1.txt");
            File.WriteAllText(res, builder.ToString());
            return res;
        }
    }
}
