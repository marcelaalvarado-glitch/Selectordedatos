using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Selector_de_datos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(checkBox1.Checked)
            {
                if(comboBox1.SelectedItem.ToString() == "Mario")
                {
                    label1.Text = "Hola Mario, usted es un docente.";
                }
                else 
                {
                    label1.Text = "Hola " + comboBox1.SelectedItem.ToString() + ", usted es un estudiante.";
                }
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            comboBox1.Enabled = checkBox1.Checked;
            if (!checkBox1.Checked)
            {
                label1.Text = "Habilite la casilla para seleccionar un nombre.";
            }

            else
            {
                label1.Text = "Seleccione un nombre de la lista.";
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.Enabled = checkBox1.Checked;
            label1.Text = "Habilite la casilla para seleccionar un nombre.";
        }
    }
}
