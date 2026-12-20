using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;

using Tyuiu.EsikovKD.Sprint5.Task3.V1.Lib;

namespace Tyuiu.EsikovKD.Sprint5.Task3.V1.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckSaveToFileTextDataValid()
        {
            DataService ds = new DataService();
            string path = ds.SaveToFileTextData(3);
            Assert.AreEqual(true, File.Exists(path));
            double res;
            using (BinaryReader reader = new BinaryReader(File.Open(path, FileMode.Open)))
            {
                res = reader.ReadDouble();
            }
            Assert.AreEqual(1.056, res);
        }
    }
}
