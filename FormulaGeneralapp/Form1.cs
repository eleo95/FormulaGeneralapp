using System;
using System.Windows.Forms;
using FormulaGeneralapp.Classes;

namespace FormulaGeneralapp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                double a = Double.Parse(this.input_a.Text);
                double b = Double.Parse(this.input_b.Text);
                double c = Double.Parse(this.input_c.Text);

                var equation = new GeneralEquation(a, b, c);


                var result = equation.Solve();

                MessageBox.Show($@" Para la ecuación {EquationPrinter.PrintGeneralEquation(equation)}, sus soluciones son:          
    {EquationPrinter.PrintRoots(result)}", "Result", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (FormatException ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {

                MessageBox.Show($"Error desconocido: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}
