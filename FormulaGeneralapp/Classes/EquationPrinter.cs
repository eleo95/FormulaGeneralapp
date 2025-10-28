using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FormulaGeneralapp.Classes
{
    public static class EquationPrinter
    {
        public static string PrintGeneralEquation(GeneralEquation equation)
        {
            return $"{equation.a}x² + {equation.b}x + {equation.c} = 0";
        }

        public static string PrintRoots((double x1, double x2) roots)
        {
            return $"Las raices son x1: {roots.x1}, x2: {roots.x2}";
        }
    }
}
