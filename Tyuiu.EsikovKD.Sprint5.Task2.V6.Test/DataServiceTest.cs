using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;

using Tyuiu.EsikovKD.Sprint5.Task2.V6.Lib;

namespace Tyuiu.EsikovKD.Sprint5.Task2.V6.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckSaveToFileTextDataValid()
        {
            DataService ds = new DataService();
            int[,] matrix =
            {
                { -2, 1, 8 },
                { -4, -7, 8 },
                { 6, 5, 5 }
            };
            string path = ds.SaveToFileTextData(matrix);
            string text = File.ReadAllText(path);
            string wait = "0;1;1" + Environment.NewLine + "0;0;1" + Environment.NewLine + "1;1;1";
            Assert.AreEqual(wait, text);
        }
    }
}
