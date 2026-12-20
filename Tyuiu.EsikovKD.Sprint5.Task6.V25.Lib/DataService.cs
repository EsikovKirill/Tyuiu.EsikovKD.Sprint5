using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.EsikovKD.Sprint5.Task6.V25.Lib
{
    public class DataService : ISprint5Task6V25
    {
        public int LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path);
            int res = 0;
            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] == '!')
                {
                    res++;
                }
            }
            return res;
        }
    }
}
