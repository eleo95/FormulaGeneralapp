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
            var equ1 = new GeneralEquation(1, 8, 12);
            var equ2 = new GeneralEquation(1, 2, 1);
            var equ3 = new GeneralEquation(1, 2, 5);
            Console.WriteLine($"Result1: discriminant {equ1.CalculateDeterminant} is positive");
            Console.WriteLine($"Result2: discriminant {equ2.CalculateDeterminant} is zero");
            Console.WriteLine($"Result3: discriminant {equ3.CalculateDeterminant} is complex");
            Console.WriteLine("------------------------");
            Console.WriteLine($"Result1: roots are {new GeneralEquationSolver(equ1)}");
            Console.WriteLine($"Result2: roots are {new GeneralEquationSolver(equ2)}");
            Console.WriteLine($"Result3: roots are {new GeneralEquationSolver(equ3)}");
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
