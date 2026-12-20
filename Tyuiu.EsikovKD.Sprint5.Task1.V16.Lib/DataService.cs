using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.EsikovKD.Sprint5.Task1.V16.Lib
{
    public class DataService : ISprint5Task1V16
    {
        public string SaveToFileTextData(int startValue, int stopValue)
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask1.txt");
            List<string> lines = new List<string>();
            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = 3;
                double fraction = denominator == 0 ? 0 : 2.0 * x / denominator;
                double y = Math.Sin(x) + fraction - Math.Cos(x) * 4 * x;
                y = Math.Round(y, 2);
                lines.Add(y.ToString());
            }
            File.WriteAllText(path, string.Join(Environment.NewLine, lines));
            return path;
        }
    }
}
