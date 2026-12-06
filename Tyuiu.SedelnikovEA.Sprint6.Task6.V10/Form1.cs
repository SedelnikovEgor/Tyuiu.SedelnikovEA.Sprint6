using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Tyuiu.SedelnikovEA.Sprint6.Task6.V10.Lib;

namespace Tyuiu.SedelnikovEA.Sprint6.Task6.V10
{
    public partial class Form1 : Form
    {
        Button buttonOpen = new Button { Location = new Point(20, 18), Width = 110, Text = "Открыть файл" };
        Button buttonDone = new Button { Location = new Point(140, 18), Width = 100, Text = "Выполнить", Enabled = false };
        Button buttonHelp = new Button { Location = new Point(250, 18), Width = 90, Text = "Справка" };
        TextBox textBoxIn = new TextBox { Location = new Point(20, 60), Size = new Size(260, 260), Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical };
        TextBox textBoxOut = new TextBox { Location = new Point(295, 60), Size = new Size(260, 260), Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical };
        OpenFileDialog openFileDialog = new OpenFileDialog { Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*" };
        string openFilePath = "";

        public Form1()
        {
            InitializeComponent();
            this.Size = new Size(595, 380);
            this.Text = "Task6.V10";

            buttonOpen.Click += (s, e) =>
            {
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    openFilePath = openFileDialog.FileName;
                    textBoxIn.Text = File.ReadAllText(openFilePath);
                    buttonDone.Enabled = true;
                }
            };

            buttonDone.Click += (s, e) => textBoxOut.Text = new DataService().CollectTextFromFile(openFilePath);
            buttonHelp.Click += (s, e) => MessageBox.Show("Таск 6 выполнил студент ... Седельников Е.А.", "Справка");

            Controls.AddRange(new Control[] { buttonOpen, buttonDone, buttonHelp, textBoxIn, textBoxOut });
        }
    }
}
