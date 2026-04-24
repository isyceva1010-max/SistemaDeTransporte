using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaDeTransporte
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // ComboBox
            comboBox1.Items.Add("Cliente Regular");
            comboBox1.Items.Add("Cliente Frecuente");
            comboBox1.Items.Add("Cliente Premium");

            // Selecciona el primero por defecto
            comboBox1.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // validacion campos vacios
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor, llena todos los campos.");
                return;
            }

            // validacion numeros mayores a 0
            double montoIngresado;
            int mesesIngresados;

            if (!double.TryParse(textBox1.Text, out montoIngresado) || montoIngresado <= 0 ||
                !int.TryParse(textBox2.Text, out mesesIngresados) || mesesIngresados <= 0)
            {
                MessageBox.Show("Ingresa valores válidos (números mayores a 0).");
                return;
            }

            // polimorfismo: Usa la referencia de la clase padre
            Prestamo miPrestamo = null;
            string tipoSeleccionado = comboBox1.SelectedItem.ToString();

            // instancia la clase hija segun selecccion
            if (tipoSeleccionado == "Cliente Regular")
            {
                miPrestamo = new PrestamoRegular(montoIngresado, mesesIngresados);
            }
            else if (tipoSeleccionado == "Cliente Frecuente")
            {
                miPrestamo = new PrestamoFrecuente(montoIngresado, mesesIngresados);
            }
            else if (tipoSeleccionado == "Cliente Premium")
            {
                miPrestamo = new PrestamoPremium(montoIngresado, mesesIngresados);
            }

            //  Ejecuta el metodo sobreescrito y muestra el total
            if (miPrestamo != null)
            {
                double total = miPrestamo.CalcularTotal();

                // Resultado en LabelResultado
                labelResultado.Text = "Total a pagar: $" + total.ToString("N2");
            }
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}