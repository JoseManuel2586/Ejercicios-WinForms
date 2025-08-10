using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejercicios_WinForms
{
    public partial class Calculadora : Form
    {
        public Calculadora()
        {
            InitializeComponent();
        }

        private void lbPrimerNumero_Click(object sender, EventArgs e)
        {

        }

        private void lbTipoOperacion_Click(object sender, EventArgs e)
        {

        }

        public double resultado = 0;
        private void btnSuma_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(textBoxNumero1.Text, out double numUno) || !double.TryParse(textBoxNumero2.Text, out double numDos))
            {
                MessageBox.Show("Debe ingresar los dos numeros para poder realizar la operacion");
                return;
            }
            resultado = Math.Round(numUno, 2) + Math.Round(numDos, 2);
            lbResultadoNumerico.Text = Math.Round(resultado, 8).ToString();
        }

        private void btnResta_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(textBoxNumero1.Text, out double numUno) || !double.TryParse(textBoxNumero2.Text, out double numDos))
            {
                MessageBox.Show("Debe ingresar los dos numeros para poder realizar la operacion");
                return;
            }
            resultado = Math.Round(numUno, 2) - Math.Round(numDos, 2);
            lbResultadoNumerico.Text = Math.Round(resultado, 8).ToString();
        }

        private void btnMultiplicacion_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(textBoxNumero1.Text, out double numUno) || !double.TryParse(textBoxNumero2.Text, out double numDos))
            {
                MessageBox.Show("Debe ingresar los dos numeros para poder realizar la operacion");
                return;
            }
            resultado = Math.Round(numUno, 2) * Math.Round(numDos, 2);
            lbResultadoNumerico.Text = Math.Round(resultado, 8).ToString();
        }

        private void btnDivision_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(textBoxNumero1.Text, out double numUno) || !double.TryParse(textBoxNumero2.Text, out double numDos))
            {
                MessageBox.Show("Debe ingresar los dos numeros para poder realizar la operacion");
                return;
            }
            if (numUno > 0 && numDos > 0)
            {
                resultado = Math.Round(numUno, 2) / Math.Round(numDos, 2);
                lbResultadoNumerico.Text = Math.Round(resultado, 8).ToString();
            }
            else
            {
                MessageBox.Show("Para realizar una division no debe de ingresar ceros");
            }

        }

        private void Clear_Click(object sender, EventArgs e)
        {
            lbResultadoNumerico.Text = "0.00";
        }
    }
}
