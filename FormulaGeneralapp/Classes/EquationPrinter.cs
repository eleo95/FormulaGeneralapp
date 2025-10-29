using System.Numerics;

namespace FormulaGeneralapp.Classes
{
    public static class EquationPrinter
    {
        public static string PrintGeneralEquation(GeneralEquation equation)
        {
            return $"{equation.a}x² + {equation.b}x + {equation.c} = 0";
        }

        public static string PrintRoots((Complex x1, Complex x2) roots)
        {


            string ComplexStringFormatter(Complex c)
            {
                string real = c.Real.ToString();
                string imaginary = c.Imaginary.ToString();
                if (c.Imaginary == 0)
                {
                    imaginary = "";

                } else if (c.Imaginary > 0)
                {
                    imaginary = $"+{imaginary}j";
                } else
                {
                    imaginary = $"{imaginary}j";
                }
                return $"{real}{imaginary}";
            }
            
            return $"Las raices son x1: {ComplexStringFormatter(roots.x1)}, x2: {ComplexStringFormatter(roots.x2)}";
        }
}
}
