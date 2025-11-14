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
    public partial class FormOneDimensionalArray : Form
    {
        private int n;
        private double[] array;
        private int currentIndex = 0;
        public FormOneDimensionalArray()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Получаем размер массива из текстового поля
                n = Convert.ToInt32(textBox1.Text);
                if (n <= 0)
                {
                    label6.Text = "Размер массива должен быть положительным числом!";
                    return;
                }

                // Создаем массив
                array = new double[n];

                label6.Text = $"Массив создан. Размер: {n}";
                UpdateInputState();

                // Устанавливаем фокус на поле ввода элемента
                txtElement.Focus();
            }
            catch (FormatException)
            {
                label6.Text = "Некорректный размер массива! Введите целое число.";
            }
            catch (Exception ex)
            {
                label6.Text = $"Ошибка: {ex.Message}";
            }
        }



        private void label6_Click(object sender, EventArgs e)
        {
           
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnEnterElement_Click(object sender, EventArgs e)
        {
            if (array == null)
            {
                label6.Text = "Сначала создайте массив!";
                return;
            }

            if (currentIndex >= n)
            {
                label6.Text = "Все элементы массива уже введены!";
                return;
            }

            try
            {
                // Пытаемся преобразовать введенное значение в число
                double value = Convert.ToDouble(txtElement.Text);
                array[currentIndex] = value;

                // Добавляем элемент в оба списка вывода
                string elementText = $"{value:F4}";
                listBox1.Items.Add(elementText);
                checkedListBox1.Items.Add(elementText);
                comboBox2.Items.Add(elementText);

                currentIndex++;
                txtElement.Clear();
                txtElement.Focus();

                label6.Text = $"Элемент mas[{currentIndex - 1}] = {value} успешно добавлен";
                UpdateInputState();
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
        private void UpdateInputState()
        {
            // Обновляем метку с текущим элементом
            label4.Text = $"mas[{currentIndex}] = ";

            // Блокируем ввод, если массив заполнен или не создан
            if (array != null && currentIndex < n)
            {
                txtElement.Enabled = true;
                btnEnterElement.Enabled = true;
            }
            else
            {
                txtElement.Enabled = false;
                btnEnterElement.Enabled = false;
            }

            // Если массив не создан, блокируем ввод элементов
            if (array == null)
            {
                txtElement.Enabled = false;
                btnEnterElement.Enabled = false;
            }
        }
        
    }

}

