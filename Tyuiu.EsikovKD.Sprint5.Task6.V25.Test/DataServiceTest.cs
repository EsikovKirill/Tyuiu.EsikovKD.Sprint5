using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;

using Tyuiu.EsikovKD.Sprint5.Task6.V25.Lib;

namespace Tyuiu.EsikovKD.Sprint5.Task6.V25.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckLoadFromDataFileValid()
        {
            DataService ds = new DataService();
            string path = Path.GetTempFileName();
            File.WriteAllText(path, "Это! Не просто! Строка! С восклицательными знаками!!!");
            int res = ds.LoadFromDataFile(path);
            Assert.AreEqual(6, res);
        }
    }
}
