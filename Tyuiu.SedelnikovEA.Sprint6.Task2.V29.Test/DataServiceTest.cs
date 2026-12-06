using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.SedelnikovEA.Sprint6.Task2.V29.Lib;

namespace Tyuiu.SedelnikovEA.Sprint6.Task2.V29.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            DataService ds = new DataService();

            int startValue = -5;
            int stopValue = 5;

            double[] valueWaitArray = new double[11]
            {
                28.05, 22.27, 17.01, 12.35, 7.51,
                -2.00, 1.62, -7.03, -12.99, -17.55, -21.43
            };

            double[] res = ds.GetMassFunction(startValue, stopValue);
            CollectionAssert.AreEqual(valueWaitArray, res);
        }
    }
}
