using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace _7
{
    public partial class Form1 : Form
    {
        // Основные переменные для работы с массивом
        public int[] massiv;
        public int kolvoElem;

        public Form1()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;

            saveFileDialog1.Filter = "Text files(*.txt)|*.txt|All files(*.*)|*.*";
            openFileDialog1.Filter = "Text files(*.txt)|*.txt|All files(*.*)|*.*";
        }


        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text)) return;

            kolvoElem = Convert.ToInt32(textBox1.Text);
            massiv = new int[kolvoElem];
            Random sluchay = new Random();

            textBox2.Clear();

            for (int i = 0; i < kolvoElem; i++)
            {
                massiv[i] = sluchay.Next(-50, 50);
                textBox2.AppendText(massiv[i].ToString() + Environment.NewLine);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (massiv == null) return;

            int summa1 = 0;
            int summa2 = 0;

            for (int i = 0; i < massiv.Length; i++)
            {
                if (i % 2 == 0)
                {
                    summa1 += massiv[i];
                }
                else
                {
                    summa2 += massiv[i];
                }
            }

            textBox3.Text = summa1.ToString();
            textBox4.Text = summa2.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            saveFileDialog1.DefaultExt = "txt";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(saveFileDialog1.FileName, textBox2.Text);
                MessageBox.Show("Файл сохранен успешно!");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string soderzhimoe = File.ReadAllText(openFileDialog1.FileName);
                textBox2.Text = soderzhimoe;

                string[] stroki = soderzhimoe.Split(new[] { Environment.NewLine, "\n" }, StringSplitOptions.RemoveEmptyEntries);
                kolvoElem = stroki.Length;
                massiv = new int[kolvoElem];
                for (int i = 0; i < kolvoElem; i++)
                {
                    int.TryParse(stroki[i], out massiv[i]);
                }
                textBox1.Text = kolvoElem.ToString();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            int n = Convert.ToInt32(textBox5.Text);
            int m = Convert.ToInt32(textBox6.Text);

            dataGridView1.RowCount = n;
            dataGridView1.ColumnCount = m;

            for (int i = 0; i < m; i++) dataGridView1.Columns[i].Width = 40;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            int rows = dataGridView1.RowCount;
            int cols = dataGridView1.ColumnCount;
            string rezultaty = "";

            for (int j = 0; j < cols; j++)
            {
                long proizvedenie = 1;
                for (int i = 0; i < rows; i++)
                {
                    if (dataGridView1[j, i].Value != null)
                    {
                        proizvedenie *= Convert.ToInt32(dataGridView1[j, i].Value);
                    }
                }
                rezultaty += proizvedenie.ToString() + "; ";
            }
            textBox7.Text = rezultaty;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            saveFileDialog1.DefaultExt = "txt";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                using (StreamWriter sw = new StreamWriter(saveFileDialog1.FileName))
                {
                    for (int i = 0; i < dataGridView1.RowCount; i++)
                    {
                        string strokaMatritsy = "";
                        for (int j = 0; j < dataGridView1.ColumnCount; j++)
                        {
                            strokaMatritsy += dataGridView1[j, i].Value?.ToString() + "\t";
                        }
                        sw.WriteLine(strokaMatritsy.TrimEnd());
                    }
                }
                MessageBox.Show("Матрица сохранена в .txt");
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string[] vseStroki = File.ReadAllLines(openFileDialog1.FileName);
                if (vseStroki.Length == 0) return;

                dataGridView1.RowCount = vseStroki.Length;

                for (int i = 0; i < vseStroki.Length; i++)
                {
                    string[] yacheyki = vseStroki[i].Split(new[] { '\t' }, StringSplitOptions.RemoveEmptyEntries);

                    if (i == 0) dataGridView1.ColumnCount = yacheyki.Length;

                    for (int j = 0; j < yacheyki.Length; j++)
                    {
                        if (j < dataGridView1.ColumnCount)
                            dataGridView1[j, i].Value = yacheyki[j].Trim();
                    }
                }
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void button9_Click(object sender, EventArgs e) 
        {
            Application.Exit();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }
    }
}