using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;

using Tyuiu.EsikovKD.Sprint5.Task7.V1.Lib;

namespace Tyuiu.EsikovKD.Sprint5.Task7.V1.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckLoadDataAndSaveValid()
        {
            DataService ds = new DataService();
            string path = Path.GetTempFileName();
            File.WriteAllText(path, "123 Привет, это тестовая строка 456.");
            string res = ds.LoadDataAndSave(path);
            string text = File.ReadAllText(res);
            Assert.AreEqual(" Привет, это тестовая строка .", text);
        }
    }
}
