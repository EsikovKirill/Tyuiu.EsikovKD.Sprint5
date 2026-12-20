using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;

using Tyuiu.EsikovKD.Sprint5.Task1.V16.Lib;

namespace Tyuiu.EsikovKD.Sprint5.Task1.V16.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckSaveToFileTextDataValid()
        {
            DataService ds = new DataService();
            string path = ds.SaveToFileTextData(-5, 5);
            string[] lines = File.ReadAllLines(path);
            Assert.AreEqual(11, lines.Length);
            Assert.AreEqual((3.3).ToString(), lines[0]);
            Assert.AreEqual((0.65).ToString(), lines[4]);
            Assert.AreEqual((0.0).ToString(), lines[5]);
            Assert.AreEqual((-0.65).ToString(), lines[6]);
            Assert.AreEqual((-3.3).ToString(), lines[10]);
        }
    }
}
