using Microsoft.VisualStudio.TestTools.UnitTesting;
using Sudoku.Teacher.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTestApp1
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void TestMethod1()
        {
            new GameBoard();
            Assert.AreEqual(0, 0);
        }
    }
}
