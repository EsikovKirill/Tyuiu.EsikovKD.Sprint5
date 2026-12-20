using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;

using Tyuiu.EsikovKD.Sprint5.Task0.V9.Lib;

namespace Tyuiu.EsikovKD.Sprint5.Task0.V9.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckSaveToFileTextDataValid()
        {
            DataService ds = new DataService();
            string path = ds.SaveToFileTextData(3);
            string text = File.ReadAllText(path);
            Assert.AreEqual(true, File.Exists(path));
            Assert.AreEqual((3.375).ToString(), text);
        }
    }
}
