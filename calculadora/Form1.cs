using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace calculadora
{
    public partial class Form1 : Form
    {
        double valor1 = 0, valor2 = 0, valores = 0,  resultado = 0;
        string funcao = "";
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            concatenarNumero("7");
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button10_Click(object sender, EventArgs e)
        {
            concatenarNumero("2");
        }

        private void botao3_Click(object sender, EventArgs e)
        {
            concatenarNumero("3");
        }

        private void botao4_Click(object sender, EventArgs e)
        {
            concatenarNumero("4");
        }

        private void botao1_Click(object sender, EventArgs e)
        {
            concatenarNumero("1");
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void botao5_Click(object sender, EventArgs e)
        {
            concatenarNumero("5");
        }

        private void botao6_Click(object sender, EventArgs e)
        {
            concatenarNumero("6");
        }

        private void botao8_Click(object sender, EventArgs e)
        {
            concatenarNumero("8");
        }

        private void botao9_Click(object sender, EventArgs e)
        {
            concatenarNumero("9");
        }

        private void botao0_Click(object sender, EventArgs e)
        {
            concatenarNumero("0");
        }

        private void botaoVirgula_Click(object sender, EventArgs e)
        {
            if(!textBoxResultado.Text.Contains(","))
            {
                if(textBoxResultado.Text == "")
                {
                    textBoxResultado.Text = "0,";
                }
                else
                {
                    textBoxResultado.Text += ",";
                }
            }
        }

        private void botaoDivisao_Click(object sender, EventArgs e)
        {
            if(textBoxResultado.Text != "")
            {
                valor1 = double.Parse(textBoxResultado.Text);
                textBoxResultado.Clear();
                funcao = "/";
                labelOperador.Text = "/";
            }
            else
            {
                MessageBox.Show("Escolha o operador para executar o cáculo", "alerta", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void botaoMultiplicacao_Click(object sender, EventArgs e)
        {
            if(textBoxResultado.Text != "")
            {
                valor1 = double.Parse(textBoxResultado.Text);
                textBoxResultado.Clear();
                funcao = "*";
                labelOperador.Text = "X";
            }else
            {
                MessageBox.Show("Escolha o operador para executar o cáculo", "alerta", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void botaoSubtracao_Click(object sender, EventArgs e)
        {
            if (textBoxResultado.Text != "")
            {
                valor1 = double.Parse(textBoxResultado.Text);
                textBoxResultado.Clear();
                funcao = "-";
                labelOperador.Text = "-";
            }
            
        }

        private void botaoSoma_Click(object sender, EventArgs e)
        {
            if(textBoxResultado.Text != "")
            {
                valor1 = double.Parse(textBoxResultado.Text);
                textBoxResultado.Clear();
                funcao = "+";
                labelOperador.Text = funcao;

            }else
            {
                MessageBox.Show("Escolha o operador para executar o cáculo", "alerta", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void botaoLimpa_Click(object sender, EventArgs e)
        {
            textBoxResultado.Clear();
            labelOperador.Text = "";
            valor1 = 0;
            valor2 = 0;
            resultado = 0;
        }

        private void botaoApagar_Click(object sender, EventArgs e)
        {
            if(textBoxResultado.Text.Length > 0)
            {
                textBoxResultado.Text = textBoxResultado.Text.Remove(textBoxResultado.TextLength - 1);
            }else
            {
                MessageBox.Show("Escolha o operador para executar o cáculo", "alerta", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void botaoIgual_Click(object sender, EventArgs e)
        {
            if (textBoxResultado.Text != "")
            {
                if (labelOperador.Text == "")
                {
                    MessageBox.Show("Escolha o operador para executar o cáculo", "alerta", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                valor2 = double.Parse(textBoxResultado.Text);

                switch (funcao)
                {
                    case "+":
                        resultado = valor1 + valor2;
                        break;
                    case "-":
                        resultado = valor1 - valor2;
                        break;
                    case "*":
                        resultado = valor1 * valor2;
                        break;
                    case "/":

                        if(valor2 == 0)
                        {
                            MessageBox.Show("O número não pode ser dividido por 0");
                            textBoxResultado.Clear();
                            return;
                        }
                        else
                        {
                            resultado = valor1 / valor2;
                        }
                        break;

                        break;
                    default:
                        return;

                }

                    textBoxResultado.Text = resultado.ToString();
            }
            else
            {
                MessageBox.Show("Insira outro número para continuar", "alerta", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            

            valor1 = 0;
            valor2 = 0;
            resultado = 0;
        }

        private void label1_Click(object sender, EventArgs e)
        {
            
        }

        private void concatenarNumero (string numero)
        {            
            textBoxResultado.Text += numero;
        }
    }
}
