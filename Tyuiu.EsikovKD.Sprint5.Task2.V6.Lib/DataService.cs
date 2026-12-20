using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.EsikovKD.Sprint5.Task2.V6.Lib
{
    public class DataService : ISprint5Task2V6
    {
        public string SaveToFileTextData(int[,] matrix)
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask2.csv");
            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);
            string[] lines = new string[rows];
            for (int i = 0; i < rows; i++)
            {
                string[] items = new string[columns];
                for (int j = 0; j < columns; j++)
                {
                    int value = matrix[i, j];
                    if (value > 0)
                    {
                        value = 1;
                    }
                    else if (value < 0)
                    {
                        value = 0;
                    }
                    items[j] = value.ToString();
                }
                lines[i] = string.Join(";", items);
            }
            File.WriteAllText(path, string.Join(Environment.NewLine, lines));
            return path;
        }
    }
}
