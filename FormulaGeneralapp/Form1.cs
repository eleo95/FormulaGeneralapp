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
            var solver = new EquationSolver();
            var equ1 = new GeneralEquation(1, 8, 12);
            var results1 = solver.SolveGeneralEquation(equ1);    
            var equ2 = new GeneralEquation(1, 2, 1);
            var results2 = solver.SolveGeneralEquation(equ2);
            var equ3 = new GeneralEquation(1, 2, 5);
            var results3 = solver.SolveGeneralEquation(equ3);
            //Console.WriteLine($"Result1: discriminant {equ1.CalculateDeterminant} is positive");
            //Console.WriteLine($"Result2: discriminant {equ2.CalculateDeterminant} is zero");
            //Console.WriteLine($"Result3: discriminant {equ3.CalculateDeterminant} is complex");
            Console.WriteLine("------------------------");
            Console.WriteLine(EquationPrinter.PrintGeneralEquation(equ1));
            Console.WriteLine(EquationPrinter.PrintRoots(results1));
            Console.WriteLine("------------------------");
            Console.WriteLine(EquationPrinter.PrintGeneralEquation(equ2));
            Console.WriteLine(EquationPrinter.PrintRoots(results2));
            Console.WriteLine("------------------------");
            Console.WriteLine(EquationPrinter.PrintGeneralEquation(equ3));
            Console.WriteLine(EquationPrinter.PrintRoots(results3));

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
