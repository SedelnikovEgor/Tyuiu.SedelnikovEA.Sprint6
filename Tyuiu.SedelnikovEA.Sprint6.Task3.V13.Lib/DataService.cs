using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.SedelnikovEA.Sprint6.Task3.V13.Lib
{
    public class DataService : ISprint6Task3V13
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetUpperBound(0) + 1;
            int columns = matrix.Length / rows;

            int[] col = new int[rows];
            for (int i = 0; i < rows; i++)
            {
                col[i] = matrix[i, 1];
            }

            Array.Sort(col);

            for (int i = 0; i < rows; i++)
            {
                matrix[i, 1] = col[i];
            }

            return matrix;
        }
    }
}
