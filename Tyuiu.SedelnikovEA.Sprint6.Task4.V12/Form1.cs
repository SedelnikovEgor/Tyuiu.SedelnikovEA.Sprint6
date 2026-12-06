using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Tyuiu.SedelnikovEA.Sprint6.Task4.V12.Lib;

namespace Tyuiu.SedelnikovEA.Sprint6.Task4.V12
{
    public partial class Form1 : Form
    {
        TextBox textBoxStart = new TextBox { Location = new Point(20, 20), Width = 50, Text = "-5" };
        TextBox textBoxStop = new TextBox { Location = new Point(80, 20), Width = 50, Text = "5" };
        Button buttonDone = new Button { Location = new Point(140, 18), Width = 90, Text = "Выполнить" };
        Button buttonSave = new Button { Location = new Point(240, 18), Width = 90, Text = "Сохранить" };
        Button buttonHelp = new Button { Location = new Point(340, 18), Width = 90, Text = "Справка" };
        TextBox textBoxResult = new TextBox { Location = new Point(20, 60), Size = new Size(150, 280), Multiline = true, ReadOnly = true };
        PictureBox graph = new PictureBox { Location = new Point(180, 60), Size = new Size(380, 280), BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
        double[] values;

        public Form1()
        {
            InitializeComponent();
            this.Size = new Size(600, 400);
            this.Text = "Task4.V12";

            buttonDone.Click += (s, e) =>
            {
                try
                {
                    values = new DataService().GetMassFunction(int.Parse(textBoxStart.Text), int.Parse(textBoxStop.Text));
                    textBoxResult.Text = string.Join(Environment.NewLine, values);
                    graph.Invalidate();
                }
                catch { MessageBox.Show("Ошибка ввода"); }
            };

            buttonSave.Click += (s, e) =>
            {
                string path = Path.Combine(Directory.GetCurrentDirectory(), "OutPutFileTask4V12.txt");
                File.WriteAllText(path, textBoxResult.Text);
                MessageBox.Show("Файл сохранен: " + path);
            };

            buttonHelp.Click += (s, e) => MessageBox.Show("Таск 4 выполнил студент ... Седельников Е.А.", "Справка");

            graph.Paint += (s, e) =>
            {
                if (values == null || values.Length < 2) return;
                double min = values.Min(), max = values.Max();
                var pts = values.Select((v, i) => new PointF(
                    20 + i * (graph.Width - 40f) / (values.Length - 1),
                    (float)(20 + (max - v) / (max - min) * (graph.Height - 40))
                )).ToArray();
                e.Graphics.DrawLines(Pens.Blue, pts);
            };

            Controls.AddRange(new Control[] { textBoxStart, textBoxStop, buttonDone, buttonSave, buttonHelp, textBoxResult, graph });
        }
    }
}
