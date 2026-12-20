using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;

using Tyuiu.EsikovKD.Sprint5.Task4.V30.Lib;

namespace Tyuiu.EsikovKD.Sprint5.Task4.V30.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckLoadFromDataFileValid()
        {
            DataService ds = new DataService();
            string path = Path.GetTempFileName();
            File.WriteAllText(path, "1.07");
            double res = ds.LoadFromDataFile(path);
            Assert.AreEqual(1.57, res);
        }
    }
}
