using System.Numerics;

namespace FormulaGeneralapp.Classes
{
    public static class EquationPrinter
    {
        public static string PrintGeneralEquation(GeneralEquation equation)
        {
			return $"x = (-{equation.b} ± √({equation.b}² - 4*{equation.a}*{equation.c})) / (2*{equation.a})";
        }
	 
	 	public static string PrintPolinomial(GeneralEquation equation)
        {
            return $"{equation.a}x² + {equation.b}x + {equation.c} = 0";
        }

        public static string PrintRoots((Complex x1, Complex x2) roots)
        {


            string ComplexStringFormatter(Complex c)
            {
                string real = c.Real.ToString("F");
                string imaginary = c.Imaginary.ToString("F");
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
            
            return $"x₁: {ComplexStringFormatter(roots.x1)}, x₂: {ComplexStringFormatter(roots.x2)}";
        }
}
}
