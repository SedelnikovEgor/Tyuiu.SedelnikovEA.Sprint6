using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Tyuiu.SedelnikovEA.Sprint6.Task5.V26.Lib;

namespace Tyuiu.SedelnikovEA.Sprint6.Task5.V26
{
    public partial class Form1 : Form
    {
        Button buttonOpen = new Button { Location = new Point(20, 18), Width = 110, Text = "Открыть файл" };
        Button buttonDone = new Button { Location = new Point(140, 18), Width = 100, Text = "Выполнить", Enabled = false };
        Button buttonHelp = new Button { Location = new Point(250, 18), Width = 90, Text = "Справка" };
        DataGridView dataGridViewNums = new DataGridView { Location = new Point(20, 60), Size = new Size(180, 280), ColumnCount = 2, RowHeadersVisible = false, AllowUserToAddRows = false, ReadOnly = true };
        PictureBox chart = new PictureBox { Location = new Point(210, 60), Size = new Size(350, 280), BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
        string path;
        double[] values;

        public Form1()
        {
            InitializeComponent();
            this.Size = new Size(600, 400);
            this.Text = "Task5.V26";
            dataGridViewNums.Columns[0].HeaderText = "№";
            dataGridViewNums.Columns[1].HeaderText = "X";

            buttonOpen.Click += (s, e) =>
            {
                using (OpenFileDialog ofd = new OpenFileDialog { Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*" })
                    if (ofd.ShowDialog() == DialogResult.OK) { path = ofd.FileName; buttonDone.Enabled = true; }
            };

            buttonDone.Click += (s, e) =>
            {
                values = new DataService().LoadFromDataFile(path);
                dataGridViewNums.Rows.Clear();
                for (int i = 0; i < values.Length; i++) dataGridViewNums.Rows.Add(i + 1, values[i]);
                chart.Invalidate();
            };

            buttonHelp.Click += (s, e) => MessageBox.Show("Таск 5 выполнил студент ... Седельников Е.А.", "Справка");

            chart.Paint += (s, e) =>
            {
                if (values == null || values.Length == 0) return;
                double max = Math.Max(values.Max(Math.Abs), 1);
                float w = (chart.Width - 40f) / values.Length;
                int zeroY = chart.Height / 2;
                e.Graphics.DrawLine(Pens.Gray, 15, zeroY, chart.Width - 15, zeroY);

                for (int i = 0; i < values.Length; i++)
                {
                    float h = (float)(Math.Abs(values[i]) / max * (zeroY - 25));
                    float y = values[i] >= 0 ? zeroY - h : zeroY;
                    e.Graphics.FillRectangle(Brushes.SteelBlue, 20 + i * w + 2, y, Math.Max(w - 4, 2), h);
                }
            };

            Controls.AddRange(new Control[] { buttonOpen, buttonDone, buttonHelp, dataGridViewNums, chart });
        }
    }
}
