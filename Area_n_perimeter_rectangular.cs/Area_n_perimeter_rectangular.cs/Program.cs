using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Area_n_perimeter_rectangular.cs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the Width : ");
            string InWidth = Console.ReadLine();

            Console.WriteLine();

            Console.Write("Enter the Height : ");
            string InHeight = Console.ReadLine();

            double Width;
            double Height;

            double.TryParse(InWidth, out Width);
            double.TryParse(InHeight, out Height);

            Console.WriteLine();

            Console.WriteLine("Width : "+ Width);
            Console.WriteLine("Height : " + Height);

            double Area = Width * Height;
            double Perimeter = 2 * (Width + Height);

            Console.WriteLine("Area is " + Width + " * " + Height + " = " + Area.ToString());
            Console.WriteLine("Perimeter is  2 * ( " + Width + "+" + Height + ") =" + Perimeter.ToString());

        }
    }
}
