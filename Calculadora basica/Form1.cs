using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculadora_basica
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string operador = "";
        double num1 = 0;
        double num2 = 0;
        double memoria = 0;

        private void bteliminarentrada_Click(object sender, EventArgs e)
        {
            textBox1.Text = "0";
            operador = "";
            num1 = 0;
            num2 = 0;
        }

        private void bteliminartodo_Click(object sender, EventArgs e)
        {
            if (textBox1.TextLength == 1) textBox1.Text = "0";
            else textBox1.Text = textBox1.Text.Substring(0, textBox1.Text.Length - 1);
        }

        private void btUNO_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0") textBox1.Text = "";
            textBox1.Text = textBox1.Text  + "1";
        }

        private void btDOS_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0") textBox1.Text = "";
            textBox1.Text = textBox1.Text  + "2";
        }

        private void btTRES_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0") textBox1.Text = "";
            textBox1.Text = textBox1.Text + "3";
        }

        private void btCUATRO_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0") textBox1.Text = "";
            textBox1.Text = textBox1.Text + "4";
        }

        private void btCINCO_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0") textBox1.Text = "";
            textBox1.Text = textBox1.Text + "5";
        }

        private void btSEIS_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0") textBox1.Text = "";
            textBox1.Text = textBox1.Text + "6";
        }

        private void btSIETE_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0") textBox1.Text = "";
            textBox1.Text = textBox1.Text + "7";
        }

        private void btOCHO_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0") textBox1.Text = "";
            textBox1.Text = textBox1.Text + "8";
        }

        private void btNUEVE_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0") textBox1.Text = "";
            textBox1.Text = textBox1.Text + "9";
        }

        private void btCERO_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "0";
        }

        private void btPUNTO_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + ".";
        }

        private void btsumar_Click(object sender, EventArgs e)
        {
            operador = "+";
            num1 = Convert.ToDouble(textBox1.Text);
            textBox1.Text = "0";
        }

        private void btrestar_Click(object sender, EventArgs e)
        {
            operador = "-";
            num1 = Convert.ToDouble(textBox1.Text);
            textBox1.Text = "0";
        }

        private void btmultiplicar_Click(object sender, EventArgs e)
        {
            operador = "*";
            num1 = Convert.ToDouble(textBox1.Text);
            textBox1.Text = "0";
        }

        private void btdivision_Click(object sender, EventArgs e)
        {
            operador = "/";
            num1 = Convert.ToDouble(textBox1.Text);
            textBox1.Text = "0";
        }

        private void btigual_Click(object sender, EventArgs e)
        {
            num2 = Convert.ToDouble(textBox1.Text);
            switch (operador)
            {
                case "+":
                        textBox1.Text=$"{num1 + num2}";
                        break;

                case "-":
                    textBox1.Text = $"{num1 - num2}";
                    break;

                case "*":
                    textBox1.Text = $"{num1 * num2}";
                    break;

                case "/":
                    textBox1.Text = $"{num1 / num2}";
                    break;

                case "^":
                    textBox1.Text = Math.Pow(num1, num2).ToString();
                    break;
            }
        }

        private void btsumarmemoria_Click(object sender, EventArgs e)
        {
            memoria += Convert.ToDouble(textBox1.Text);
        }

        private void btrestarmemoria_Click(object sender, EventArgs e)
        {
            memoria -= Convert.ToDouble(textBox1.Text);
        }

        private void btvaciarmemoria_Click(object sender, EventArgs e)
        {
            memoria = 0;
        }

        private void btmostrarmemoria_Click(object sender, EventArgs e)
        {
            textBox1.Text = memoria.ToString();
        }

        private void btrexponente_Click(object sender, EventArgs e)
        {
            num1 = Convert.ToDouble(textBox1.Text);
            operador = "^";
            textBox1.Text = "0";
        }

        private void btraizcuadrada_Click(object sender, EventArgs e)
        {
            double valor = Convert.ToDouble(textBox1.Text);
            textBox1.Text = Math.Sqrt(valor).ToString();
        }

        private void btpi_Click(object sender, EventArgs e)
        {
            textBox1.Text = Math.PI.ToString();
        }

        private void btlogaritmo_Click(object sender, EventArgs e)
        {
            double valor = Convert.ToDouble(textBox1.Text);
            textBox1.Text = Math.Log10(valor).ToString();
        }

        private void btraizcubica_Click(object sender, EventArgs e)
        {
            double valor = Convert.ToDouble(textBox1.Text);
            textBox1.Text = Math.Pow(valor, 1.0 / 3.0).ToString();
        }

        private void btseno_Click(object sender, EventArgs e)
        {
            double valor = Convert.ToDouble(textBox1.Text);
            // Math.Sin espera radianes, convertimos de grados a radianes
            double radianes = valor * (Math.PI / 180);
            textBox1.Text = Math.Sin(radianes).ToString();
        }

        private void btcoseno_Click(object sender, EventArgs e)
        {
            double valor = Convert.ToDouble(textBox1.Text);
            double radianes = valor * (Math.PI / 180);
            textBox1.Text = Math.Cos(radianes).ToString();
        }

        private void bttangente_Click(object sender, EventArgs e)
        {
            double valor = Convert.ToDouble(textBox1.Text);
            double radianes = valor * (Math.PI / 180);
            textBox1.Text = Math.Tan(radianes).ToString();
        }
    }
}
