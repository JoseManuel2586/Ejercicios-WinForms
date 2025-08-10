using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.DirectoryServices;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Ejercicios_WinForms
{
    public partial class ConversorCelsiusFahrenheit : Form
    {
        public ConversorCelsiusFahrenheit()
        {
            InitializeComponent();
        }

        private void lbTipoTemperatura_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnConvertir_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            if (!double.TryParse(textBoxTemp.Text, out double temp) || textBoxTemp.Text == "")
            {
                errorProvider1.SetError(textBoxTemp, "Ingrese una Temperatura en numeros");
                return;
            }
            if (string.IsNullOrWhiteSpace(comBoxTipoTemp.Text))
            {
                errorProvider1.SetError(comBoxTipoTemp, "Debe seleccionar una opcion de temperatura a convertir");
                return;
            }

            if(comBoxTipoTemp.Text == "Celsius a Fahrenheit")
            {
                MessageBox.Show($"El resultado es: {ResultadoCelsius(temp)} Fahrenheit");
            }else if(comBoxTipoTemp.Text == "Fahrenheit a Celsius")
            {
                MessageBox.Show($"El resultado es: {ResultadoFarenheit(temp)} Fahrenheit");
            }
        }

        public double resultado = 0;
        public double ResultadoCelsius(double temp)
        {
            resultado = (temp * (9.0 / 5.0)) + 32;
            return Math.Round(resultado,2);
        }
        public double ResultadoFarenheit(double temp)
        {
            resultado = (temp - 32) / (9.0 / 5.0);
            return Math.Round(resultado,2);
        }
        private void comBoxTipoTemp_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void ConversorCelsiusFahrenheit_Load(object sender, EventArgs e)
        {
            comBoxTipoTemp.Items.Add("Celsius a Fahrenheit");
            comBoxTipoTemp.Items.Add("Fahrenheit a Celsius");
            
        }
    }
}
