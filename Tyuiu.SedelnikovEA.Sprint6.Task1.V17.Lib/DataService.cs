using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.SedelnikovEA.Sprint6.Task1.V17.Lib
{
    public class DataService : ISprint6Task1V17
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = (stopValue - startValue) + 1;
            double[] valueArray = new double[len];
            int count = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = Math.Sin(x) - 3 + x;
                if (denominator == 0)
                {
                    valueArray[count] = 0;
                }
                else
                {
                    double y = ((3 * x - 1.5) / denominator) + 2;
                    valueArray[count] = Math.Round(y, 2);
                }
                count++;
            }
            return valueArray;
        }
    }
}