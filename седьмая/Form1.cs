using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace седьмая
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void пользователиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Раздел 'Пользователи' в разработке", "Информация");
        }

        private void статистикаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Раздел 'Статистика' в разработке", "Информация");
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Лабораторная работа №7 Разработка GUI на C#", "О программе");
        }


        private void одномерныйМассивToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            FormOneDimensionalArray form = new FormOneDimensionalArray();
            form.Show();
            
        }


        private void умножениеМатрицToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            FormMatrixMultiplication form = new FormMatrixMultiplication();
            form.Show();
        }

        private void двумерныйМассивToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            FormTwoDimensionalArray form = new FormTwoDimensionalArray();
            form.Show();
        }
    }
}
