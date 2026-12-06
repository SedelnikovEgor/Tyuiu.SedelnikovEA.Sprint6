using System;
using System.Drawing;
using System.Windows.Forms;
using Tyuiu.SedelnikovEA.Sprint6.Task1.V17.Lib;

namespace Tyuiu.SedelnikovEA.Sprint6.Task1.V17
{
    public partial class Form1 : Form
    {
        TextBox textBoxStart = new TextBox { Location = new Point(20, 20), Width = 60, Text = "-5" };
        TextBox textBoxStop = new TextBox { Location = new Point(90, 20), Width = 60, Text = "5" };
        Button buttonDone = new Button { Location = new Point(160, 18), Width = 100, Text = "Выполнить" };
        TextBox textBoxResult = new TextBox { Location = new Point(20, 60), Size = new Size(240, 280), Multiline = true, ReadOnly = true, Font = new Font("Consolas", 10) };

        public Form1()
        {
            InitializeComponent();
            this.Size = new Size(300, 400);
            this.Text = "Task1.V17";

            buttonDone.Click += buttonDone_Click;
            Controls.AddRange(new Control[] { textBoxStart, textBoxStop, buttonDone, textBoxResult });
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            try
            {
                int start = int.Parse(textBoxStart.Text);
                int stop = int.Parse(textBoxStop.Text);
                double[] res = new DataService().GetMassFunction(start, stop);

                textBoxResult.Text = "+-------+-------+\r\n|   X   |  f(x) |\r\n+-------+-------+\r\n";
                for (int i = 0; i < res.Length; i++)
                {
                    textBoxResult.AppendText($"|{start + i,5}  |{res[i],6:f2} |\r\n");
                }
                textBoxResult.AppendText("+-------+-------+");
            }
            catch
            {
                MessageBox.Show("Ошибка ввода данных");
            }
        }
    }
}
