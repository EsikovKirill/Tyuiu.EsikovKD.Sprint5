using tyuiu.cources.programming.interfaces.Sprint5;
using System.Globalization;

namespace Tyuiu.EsikovKD.Sprint5.Task4.V30.Lib
{
    public class DataService : ISprint5Task4V30
    {
        public double LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path).Trim();
            double x = Convert.ToDouble(text, CultureInfo.InvariantCulture);
            double y = Math.Pow(x, 3) - Math.Tan(x) + 2.03 * x;
            y = Math.Round(y, 3);
            return y;
        }
    }
}
