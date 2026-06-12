using PromedioCincoNumeros.Controlador;
using PromedioCincoNumeros.Modelo;

namespace PromedioCincoNumeros
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                double num1 = Convert.ToDouble(TbNumUno.Text);
                double num2 = Convert.ToDouble(TbNumDos.Text);
                double num3 = Convert.ToDouble(TbNumTres.Text);
                double num4 = Convert.ToDouble(TbNumCuatro.Text);
                double num5 = Convert.ToDouble(TbNumCinco.Text);

                funcionPromedio promedio = new funcionPromedio();

                double resultado = promedio.Promedio(num1, num2, num3, num4, num5);

                LblResultado.Text = resultado.ToString("0.00");


                double suma = promedio.Suma(num1, num2, num3, num4, num5);

                LblSuma.Text = suma.ToString("0.00");

                Numeros numeros = new Numeros();

                numeros.numeroUno = num1;
                numeros.numeroDos = num2;
                numeros.numeroTres = num3;
                numeros.numeroCuatro = num4;
                numeros.numeroCinco = num5;

            }
            catch (FormatException)
            {
                MessageBox.Show("Por favor, ingrese números válidos en los campos de texto.", "Error de formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            TbNumUno.Clear();
            TbNumDos.Clear();
            TbNumTres.Clear();
            TbNumCuatro.Clear();
            TbNumCinco.Clear();
            LblSuma.Text = "0"; 
            LblResultado.Text = "0";
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void TbNumTres_TextChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click_1(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void TbNumDos_TextChanged(object sender, EventArgs e)
        {

        }

        private void TbNumCuatro_TextChanged(object sender, EventArgs e)
        {

        }

        private void TbNumCinco_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
