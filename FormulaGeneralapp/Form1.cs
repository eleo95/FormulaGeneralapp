using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
            double a = Double.Parse(this.input_a.Text);
            double b = Double.Parse(this.input_b.Text);
            double c = Double.Parse(this.input_c.Text);

            var equation = new GeneralEquation(a, b, c);

            var solver = new GeneralEquationSolver();

            var result = solver.Solve(equation);

            //this.label_result.Text = EquationPrinter.PrintRoots(result);
            MessageBox.Show($@" Para la ecuación {EquationPrinter.PrintGeneralEquation(equation)}, sus soluciones son:          
    {EquationPrinter.PrintRoots(result)}", "Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
