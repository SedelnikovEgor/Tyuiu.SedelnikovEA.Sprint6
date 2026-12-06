using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using Tyuiu.SedelnikovEA.Sprint6.Task3.V13.Lib;

namespace Tyuiu.SedelnikovEA.Sprint6.Task3.V13
{
    public partial class Form1 : Form
    {
        DataService ds = new DataService();
        int[,] mtrx = new int[5, 5]
        {
            { -7,  34, -2, 25,   5 },
            { -16, -12, 30, -3,  17 },
            { 3,  -15, 12,  5,  -5 },
            { 17,  22, -3, 32, -11 },
            { 9,   28,  1, -9,  -2 }
        };

        DataGridView dataGridViewMatrix = new DataGridView { Location = new Point(20, 60), Size = new Size(190, 140), ColumnHeadersVisible = false, RowHeadersVisible = false, AllowUserToAddRows = false, ReadOnly = true };
        DataGridView dataGridViewResult = new DataGridView { Location = new Point(230, 60), Size = new Size(190, 140), ColumnHeadersVisible = false, RowHeadersVisible = false, AllowUserToAddRows = false, ReadOnly = true };
        Button buttonDone = new Button { Location = new Point(20, 20), Width = 120, Text = "Выполнить" };
        Button buttonHelp = new Button { Location = new Point(150, 20), Width = 120, Text = "Справка" };

        public Form1()
        {
            InitializeComponent();
            this.Size = new Size(460, 260);
            this.Text = "Спринт 6 | Таск 3 | Вариант 13 | Седельников Е.А.";

            this.Load += FormMain_Load;
            buttonDone.Click += buttonDone_Click;
            buttonHelp.Click += buttonHelp_Click;

            Controls.AddRange(new Control[] { buttonDone, buttonHelp, dataGridViewMatrix, dataGridViewResult });
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            int rows = mtrx.GetUpperBound(0) + 1;    // количество строк
            int columns = mtrx.Length / rows;        // количество столбцов

            dataGridViewMatrix.ColumnCount = columns;
            dataGridViewMatrix.RowCount = rows;

            // задаем ширину столбцов
            for (int i = 0; i < columns; i++)
            {
                dataGridViewMatrix.Columns[i].Width = 35;
            }

            // заполняем сетку данными из массива
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    dataGridViewMatrix.Rows[i].Cells[j].Value = Convert.ToString(mtrx[i, j]);
                }
            }
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            int[,] res = ds.Calculate(mtrx);

            int rows = res.GetUpperBound(0) + 1;
            int columns = res.Length / rows;

            dataGridViewResult.ColumnCount = columns;
            dataGridViewResult.RowCount = rows;

            for (int i = 0; i < columns; i++)
            {
                dataGridViewResult.Columns[i].Width = 35;
            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    dataGridViewResult.Rows[i].Cells[j].Value = Convert.ToString(res[i, j]);
                }
            }
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 3 выполнил студент группы ... Седельников Е.А.", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
