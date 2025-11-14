using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace седьмая
{
    public partial class FormMatrixMultiplication : Form
    {
        private int m, n, p;
        private double[,] A, B, C;

        public FormMatrixMultiplication()
        {
            InitializeComponent();
        }

        

        private void FormMatrixMultiplication_Load(object sender, EventArgs e) { }

        

        private void button1_Click(object sender, EventArgs e)
        {
            //создание матриц
            m = Convert.ToInt32(textBox1.Text);
            n = Convert.ToInt32(textBox2.Text);
            p = Convert.ToInt32(textBox3.Text);
            A = new double[m, n];
            B = new double[n, p];
            C = new double[m, p];
            //Чистка DGView, если они не пусты
            int k = 0;
            k = dataGridView1.ColumnCount;
            if (k != 0)
                for (int i = 0; i < k; i++)
                    dataGridView1.Columns.RemoveAt(0);
            dataGridView2.Columns.Clear();
            dataGridView3.Columns.Clear();
            //Заполнение DGView столбцами
            AddColumns(n, dataGridView1);
            AddColumns(p, dataGridView2);
            AddColumns(p, dataGridView3);
            //Заполнение DGView строками
            AddRows(m, dataGridView1);
            AddRows(n, dataGridView2);
            AddRows(m, dataGridView3);
        }

        private void AddColumns(int n, DataGridView dgw)
        {
            //добавляет n столбцов в элемент управления dgw
            //Заполнение DGView столбцами
            DataGridViewColumn column;
            for (int i = 0; i < n; i++)
            {
                column = new DataGridViewTextBoxColumn();
                column.DataPropertyName = "Column" + i.ToString();
                column.Name = "Column" + i.ToString();
                dgw.Columns.Add(column);
            }
        }
        private void AddRows(int m, DataGridView dgw)
        {
            //добавляет m строк в элемент управления dgw
            //Заполнение DGView строками
            for (int i = 0; i < m; i++)
            {
                dgw.Rows.Add();
                dgw.Rows[i].HeaderCell.Value = "row" +i.ToString();
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            string elem = "";
            bool correct = true;
            for (int i = 0; i < m; i++)
                for (int j = 0; j < n; j++)
                {
                    try
                    {
                        elem = dataGridView1.Rows[i].Cells[j].Value.ToString();
                        A[i, j] = Convert.ToDouble(elem);
                        label8.Text = "";
                    }
                    catch (Exception any)
                    {
                        label8.Text = "Значение элемента" +
                    "A[" +i.ToString() + ", " +j.ToString() + " ]" + " не корректно. Повторите ввод!";
                        dataGridView1.Rows[i].Cells[j].Selected = true;
                        return;
                    }
                }
            for (int i = 0; i < n; i++)
                for (int j = 0; j < p; j++)
                {
                    do
                    {
                        correct = true;
                        try
                        {
                            elem =
                            dataGridView2.Rows[i].Cells[j].Value.ToString();
                            B[i, j] = Convert.ToDouble(elem);
                            label9.Text = "";
                        }
                        catch (Exception any)
                        {
                            label9.Text = "Значение элемента" +
                            "B[" + i.ToString() + ", " + j.ToString() + "]" + " не корректно. Повторите ввод!";
                            dataGridView2.Rows[i].Cells[j].Selected = true;
                            FormMatrixMultiplication form = new FormMatrixMultiplication();
                            form.label1.Text =
                           "B[" + i.ToString() + "," + j.ToString() + "] = ";
                            form.ShowDialog();
                            dataGridView2.Rows[i].Cells[j].Value = form.textBox1.Text;
                            correct = false;
                        }
                    } while (!correct);
                }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            MultMatr(A, B, C);
            FillDG();
        }
        void MultMatr(double[,] A, double[,] B, double[,] C)
        {
            int m = A.GetLength(0);
            int n = A.GetLength(1);
            int p = B.GetLength(1);
            double S = 0;
            for (int i = 0; i < m; i++)
                for (int j = 0; j < p; j++)
                {
                    S = 0;
                    for (int k = 0; k < n; k++)
                        S += A[i, k] * B[k, j];
                    C[i, j] = S;
                }
        }
        void FillDG()
        {
            for (int i = 0; i < m; i++)
                for (int j = 0; j < p; j++)
                    dataGridView3.Rows[i].Cells[j].Value
                    = C[i, j].ToString();
        }
    }
    
}
