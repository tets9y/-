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
    public partial class FormTwoDimensionalArray : Form
    {
        private int[,] array2D;
        private int n = 0;
        private int m = 0;
        private int currentN = 0;
        private int currentM = 0;
        public FormTwoDimensionalArray()
        {
            InitializeComponent();

        }


        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void FormTwoDimensionalArray_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                n = Convert.ToInt32(textBox1.Text);
                m = Convert.ToInt32(textBox2.Text);

                if (n <= 0 || m <= 0)
                {
                    label6.Text = "Размеры массива должны быть положительными числами!";
                    return;
                }

                // Создаем двумерный массив
                array2D = new int[n, m];

                // Инициализируем массив нулями
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < m; j++)
                    {
                        array2D[i, j] = 0;
                    }
                }

                // Настраиваем ListBox для отображения структуры массива
                SetupListBoxFor2DArray();

                // Сбрасываем текущие индексы
                currentN = 0;
                currentM = 0;

                label6.Text = $"Двумерный массив {n}x{m} создан. Введите элемент [0,0]";
                UpdateInputState();
                UpdateCurrentElementLabel();

                txtElement.Focus();
            }
            catch (FormatException)
            {
                label6.Text = "Некорректные размеры массива! Введите целые числа.";
            }
            catch (Exception ex)
            {
                label6.Text = $"Ошибка: {ex.Message}";
            }
        }

        private void SetupListBoxFor2DArray()
        {
            listBox1.Items.Clear();
            listBox1.MultiColumn = true;
            listBox1.ColumnWidth = 60;
        }

        private void btnEnterElement_Click(object sender, EventArgs e)
        {
            if (array2D == null)
            {
                label6.Text = "Сначала создайте массив!";
                return;
            }

            try
            {
                int value = Convert.ToInt32(txtElement.Text);

                // Записываем значение в текущую позицию массива
                array2D[currentN, currentM] = value;

                // Обновляем отображение в ListBox
                UpdateListBoxDisplay();

                // Переходим к следующему элементу
                MoveToNextElement();

                label6.Text = $"Элемент [{currentN},{currentM}] = {value} успешно добавлен";
                txtElement.Clear();
                txtElement.Focus();
            }
            catch (FormatException)
            {
                label6.Text = "Некорректное значение элемента! Введите число.";
                txtElement.Focus();
                txtElement.SelectAll();
            }
            catch (Exception ex)
            {
                label6.Text = $"Ошибка: {ex.Message}";
            }
        }

        private void MoveToNextElement()
        {
            currentM++;
            if (currentM >= m)
            {
                currentM = 0;
                currentN++;
                if (currentN >= n)
                {
                    currentN = n - 1;
                    currentM = m - 1;
                    label6.Text = "Все элементы массива заполнены!";
                    txtElement.Enabled = false;
                    btnEnterElement.Enabled = false;
                }
            }
            UpdateCurrentElementLabel();
        }

        private void UpdateCurrentElementLabel()
        {
            // Обновляем метку для отображения текущего элемента
            // Если у вас есть отдельный label для этого, используйте его
            // Иначе можно показывать в label6 или в другом месте
            if (array2D != null && currentN < n && currentM < m)
            {
                // Если есть отдельный label для текущего элемента, используйте:
                // lblCurrentElement.Text = $"Введите элемент [{currentRow},{currentCol}]:";

                // Иначе показываем в основном сообщении:
                label6.Text = $"Введите элемент [{currentN},{currentM}]:";
            }
        }

        private void UpdateListBoxDisplay()
        {
            // Очищаем и перестраиваем отображение
            listBox1.Items.Clear();

            // Добавляем строки с данными
            for (int i = 0; i < n; i++)
            {
                StringBuilder rowBuilder = new StringBuilder();

                for (int j = 0; j < m; j++)
                {
                    rowBuilder.Append($"{array2D[i, j],8:F2}");
                }

                listBox1.Items.Add(rowBuilder.ToString());
            }
        }

        private void UpdateInputState()
        {
            if (array2D != null && currentN < n && currentM < m)
            {
                txtElement.Enabled = true;
                btnEnterElement.Enabled = true;
            }
            else
            {
                txtElement.Enabled = false;
                btnEnterElement.Enabled = false;
            }
        }

        
}
}
