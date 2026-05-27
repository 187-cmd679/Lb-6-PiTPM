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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Calcul newForm = new Calcul();
            newForm.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Zametki newForm = new Zametki();
            newForm.Show();
        }
    }
}
