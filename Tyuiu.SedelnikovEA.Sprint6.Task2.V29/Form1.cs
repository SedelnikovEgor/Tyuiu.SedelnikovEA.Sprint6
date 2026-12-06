using System;
using System.Drawing;
using System.Windows.Forms;
using Tyuiu.SedelnikovEA.Sprint6.Task2.V29.Lib;

namespace Tyuiu.SedelnikovEA.Sprint6.Task2.V29
{
    public partial class Form1 : Form
    {
        TextBox textBoxStart = new TextBox { Location = new Point(20, 20), Width = 60, Text = "-5" };
        TextBox textBoxStop = new TextBox { Location = new Point(90, 20), Width = 60, Text = "5" };
        Button buttonDone = new Button { Location = new Point(160, 18), Width = 100, Text = "Выполнить" };
        DataGridView dataGridViewResult = new DataGridView
        {
            Location = new Point(20, 60),
            Size = new Size(240, 280),
            ColumnCount = 2,
            RowHeadersVisible = false,
            AllowUserToAddRows = false,
            ReadOnly = true
        };

        public Form1()
        {
            InitializeComponent();
            this.Size = new Size(300, 400);
            this.Text = "Task2.V29";

            dataGridViewResult.Columns[0].HeaderText = "X";
            dataGridViewResult.Columns[1].HeaderText = "f(x)";

            buttonDone.Click += buttonDone_Click;
            Controls.AddRange(new Control[] { textBoxStart, textBoxStop, buttonDone, dataGridViewResult });
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            try
            {
                int start = int.Parse(textBoxStart.Text);
                int stop = int.Parse(textBoxStop.Text);
                double[] res = new DataService().GetMassFunction(start, stop);

                dataGridViewResult.Rows.Clear();
                for (int i = 0; i < res.Length; i++)
                {
                    dataGridViewResult.Rows.Add(start + i, res[i]);
                }
            }
            catch
            {
                MessageBox.Show("Ошибка ввода данных");
            }
        }
    }
}
