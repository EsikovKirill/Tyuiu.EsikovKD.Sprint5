using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;

using Tyuiu.EsikovKD.Sprint5.Task5.V20.Lib;

namespace Tyuiu.EsikovKD.Sprint5.Task5.V20.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckLoadFromDataFileValid()
        {
            DataService ds = new DataService();
            string path = Path.GetTempFileName();
            File.WriteAllText(path, "1 13 19 8.78 17.47 -2.97 6.58 8.42 4 17.18 3 18.65 5 13.55 17.86 -8.61 -0.81 13.43 16.86 14.56");
            double res = ds.LoadFromDataFile(path);
            Assert.AreEqual(3.25, res);
        }
    }
}
