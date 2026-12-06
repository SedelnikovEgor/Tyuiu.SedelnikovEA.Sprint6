using System;
using System.Drawing;
using System.Windows.Forms;
using Tyuiu.SedelnikovEA.Sprint6.Task0.V20.Lib;

namespace Tyuiu.SedelnikovEA.Sprint6.Task0.V20
{
    public partial class FormMain : Form
    {
        private TextBox textBoxVarX;
        private TextBox textBoxResult;
        private Button buttonDone;

        public FormMain()
        {
            InitializeComponent();
            SetupControls();
        }

        private void SetupControls()
        {
            this.Text = "Спринт 6 | Таск 0 | Вариант 20 | Седельников Е.А.";
            this.Size = new Size(420, 220);

            Label labelVarX = new Label()
            {
                Text = "Переменная X:",
                Location = new Point(20, 25),
                AutoSize = true
            };

            textBoxVarX = new TextBox()
            {
                Location = new Point(140, 22),
                Width = 100,
                Text = "3"
            };
            textBoxVarX.KeyPress += textBoxVarX_KeyPress;

            Label labelResult = new Label()
            {
                Text = "Результат:",
                Location = new Point(20, 65),
                AutoSize = true
            };

            textBoxResult = new TextBox()
            {
                Location = new Point(140, 62),
                Width = 100,
                ReadOnly = true
            };

            buttonDone = new Button()
            {
                Text = "Выполнить",
                Location = new Point(140, 105),
                Width = 100,
                Height = 30
            };
            buttonDone.Click += buttonDone_Click;

            this.Controls.Add(labelVarX);
            this.Controls.Add(textBoxVarX);
            this.Controls.Add(labelResult);
            this.Controls.Add(textBoxResult);
            this.Controls.Add(buttonDone);
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            try
            {
                textBoxResult.Text = Convert.ToString(ds.Calculate(Convert.ToInt32(textBoxVarX.Text)));
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBoxVarX_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar <= 47 || e.KeyChar >= 58) && (e.KeyChar != ',') && (e.KeyChar != 8))
            {
                e.Handled = true;
            }
        }
    }
}
