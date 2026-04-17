using System;

namespace GeometryExample
{
    class Cylinder
    {
        public double Radius { get; set; }
        public double Height { get; set; }

        double BaseArea, LateralArea, TotalArea, Volume;

        // Process method
        public void Process()
        {
            BaseArea = Radius * Radius * Math.PI;
            LateralArea = 2 * Math.PI * Radius * Height;
            TotalArea = 2 * Math.PI * Radius * (Height + Radius);
            Volume = Math.PI * Radius * Radius * Height;
        }

        // Result method
        public void Result()
        {
            Console.WriteLine("\nCylinder Characteristics");
            Console.WriteLine("Radius: {0}, Height: {1}", Radius, Height);
            Console.WriteLine("Base Area: {0:F2}", BaseArea);
            Console.WriteLine("Lateral Area: {0:F2}", LateralArea);
            Console.WriteLine("Total Area: {0:F2}", TotalArea);
            Console.WriteLine("Volume: {0:F2}", Volume);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Cylinder c = new Cylinder();

            Console.WriteLine("Enter the dimensions of the cylinder");

            Console.Write("Radius: ");
            c.Radius = Convert.ToDouble(Console.ReadLine());

            Console.Write("Height: ");
            c.Height = Convert.ToDouble(Console.ReadLine());

            c.Process();
            c.Result();
        }
    }
}