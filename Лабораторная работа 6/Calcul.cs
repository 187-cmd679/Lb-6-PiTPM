using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Лабораторная_работа_6
{
    public partial class Calcul : Form
    {

        private double value = 0;
        private string operation = "";
        private bool operation_pressed = false;

        public Calcul()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Калькулятор";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false; // Фиксированный размер
            textBox1.Text = "0";
        }

        private void button18_Click(object sender, EventArgs e)
        {
            listBox1.Visible = !listBox1.Visible;
        }

        private void button_Click(object sender, EventArgs e)
        {
            if ((textBox1.Text == "0") || (operation_pressed))
                textBox1.Clear();

            operation_pressed = false;
            Button b = (Button)sender;

            // Обработка десятичной запятой
            if (b.Text == ",")
            {
                if (!textBox1.Text.Contains(","))
                    textBox1.Text = textBox1.Text + b.Text;
            }
            else
            {
                textBox1.Text = textBox1.Text + b.Text;
            }
        }

        // Событие для ВСЕХ кнопок операций (+, -, *, /)
        private void operator_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            operation = b.Text;
            value = Double.Parse(textBox1.Text);
            operation_pressed = true;
        }

        private void button12_Click(object sender, EventArgs e)
        {
            operation_pressed = false;
            double num2 = Double.Parse(textBox1.Text);
            double result = 0;
            bool isError = false;

            switch (operation)
            {
                case "+": result = value + num2; break;
                case "-": result = value - num2; break;
                case "*": result = value * num2; break;
                case "/":
                    // Обработка деления на ноль
                    if (num2 == 0)
                    {
                        MessageBox.Show("Деление на ноль невозможно!", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        isError = true;
                    }
                    else
                    {
                        result = value / num2;
                    }
                    break;
                default:
                    isError = true;
                    break;
            }

            if (!isError)
            {
                textBox1.Text = result.ToString();
                // Добавление в историю
                listBox1.Items.Add($"{value} {operation} {num2} = {result}");
            }
            else
            {
                textBox1.Text = "0";
            }
        }

        private void button17_Click(object sender, EventArgs e)
        {
            textBox1.Text = "0";
            value = 0;
            operation = "";
        }

        private void Calcul_Load(object sender, EventArgs e)
        {

        }
    }
}
