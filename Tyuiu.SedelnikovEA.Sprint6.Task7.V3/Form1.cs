using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Tyuiu.SedelnikovEA.Sprint6.Task7.V3.Lib;

namespace Tyuiu.SedelnikovEA.Sprint6.Task7.V3
{
    public partial class Form1 : Form
    {
        Button buttonOpen = new Button { Location = new Point(20, 18), Width = 110, Text = "Открыть файл" };
        Button buttonDone = new Button { Location = new Point(140, 18), Width = 100, Text = "Выполнить", Enabled = false };
        Button buttonSave = new Button { Location = new Point(250, 18), Width = 100, Text = "Сохранить", Enabled = false };
        Button buttonHelp = new Button { Location = new Point(360, 18), Width = 90, Text = "Справка" };

        DataGridView dataGridViewIn = new DataGridView { Location = new Point(20, 60), Size = new Size(340, 280), ColumnHeadersVisible = false, RowHeadersVisible = false, AllowUserToAddRows = false, ReadOnly = true };
        DataGridView dataGridViewOut = new DataGridView { Location = new Point(375, 60), Size = new Size(340, 280), ColumnHeadersVisible = false, RowHeadersVisible = false, AllowUserToAddRows = false, ReadOnly = true };

        OpenFileDialog openFileDialog = new OpenFileDialog { Filter = "Значения, разделенные запятыми (*.csv)|*.csv|Все файлы (*.*)|*.*" };
        SaveFileDialog saveFileDialog = new SaveFileDialog { Filter = "Значения, разделенные запятыми (*.csv)|*.csv|Все файлы (*.*)|*.*", FileName = "OutPutFileTask7.csv" };
        string openFilePath = "";

        public Form1()
        {
            InitializeComponent();
            this.Size = new Size(755, 400);
            this.Text = "Task7.V3";

            buttonOpen.Click += (s, e) =>
            {
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    openFilePath = openFileDialog.FileName;
                    string[] lines = File.ReadAllLines(openFilePath).Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();
                    int rows = lines.Length, cols = lines[0].Split(';').Length;
                    int[,] mtrx = new int[rows, cols];
                    for (int i = 0; i < rows; i++)
                        for (int j = 0; j < cols; j++)
                            mtrx[i, j] = Convert.ToInt32(lines[i].Split(';')[j]);

                    FillGrid(dataGridViewIn, mtrx);
                    buttonDone.Enabled = true;
                }
            };

            buttonDone.Click += (s, e) =>
            {
                FillGrid(dataGridViewOut, new DataService().GetMatrix(openFilePath));
                buttonSave.Enabled = true;
            };

            buttonSave.Click += (s, e) =>
            {
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    var lines = Enumerable.Range(0, dataGridViewOut.RowCount).Select(i =>
                        string.Join(";", Enumerable.Range(0, dataGridViewOut.ColumnCount).Select(j => dataGridViewOut.Rows[i].Cells[j].Value)));
                    File.WriteAllLines(saveFileDialog.FileName, lines);
                }
            };

            buttonHelp.Click += (s, e) => MessageBox.Show("Таск 7 выполнил студент ... Седельников Е.А.", "Справка");

            Controls.AddRange(new Control[] { buttonOpen, buttonDone, buttonSave, buttonHelp, dataGridViewIn, dataGridViewOut });
        }

        private void FillGrid(DataGridView dgv, int[,] matrix)
        {
            int rows = matrix.GetLength(0), cols = matrix.GetLength(1);
            dgv.ColumnCount = cols;
            dgv.RowCount = rows;
            for (int j = 0; j < cols; j++) dgv.Columns[j].Width = 35;
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    dgv.Rows[i].Cells[j].Value = matrix[i, j];
        }
    }
}
