using tyuiu.cources.programming.interfaces.Sprint5;
using System.Globalization;

namespace Tyuiu.EsikovKD.Sprint5.Task5.V20.Lib
{
    public class DataService : ISprint5Task5V20
    {
        public double LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path);
            string[] items = text.Split(new char[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            double sum = 0;
            int count = 0;
            for (int i = 0; i < items.Length; i++)
            {
                double value = Convert.ToDouble(items[i], CultureInfo.InvariantCulture);
                if (value == Math.Floor(value) && value >= -10 && value <= 10)
                {
                    sum += value;
                    count++;
                }
            }
            double res = count == 0 ? 0 : Math.Round(sum / count, 3);
            return res;
        }
    }
}
