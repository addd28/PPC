using System;

namespace AnimalInheritance
{
    class Animal
    {
        protected double weight;
        protected string name = "";

        // SetMe method
        public void SetMe(double weight, string name)
        {
            this.weight = weight;
            this.name = name;
        }

        // Show method
        public virtual void Show()
        {
            Console.WriteLine("Name: {0}, Weight: {1}", name, weight);
        }
    }

    class Lion : Animal
    {
        // Constructor
        public Lion(double weight, string name)
        {
            SetMe(weight, name);
        }

        // Override Show
        public override void Show()
        {
            Console.WriteLine("Lion - Name: {0}, Weight: {1}", name, weight);
        }
    }

    class Tiger : Animal
    {
        // Constructor
        public Tiger(double weight, string name)
        {
            SetMe(weight, name);
        }

        // Override Show
        public override void Show()
        {
            Console.WriteLine("Tiger - Name: {0}, Weight: {1}", name, weight);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Tiger tiger = new Tiger(100, "Tiger");
            Lion lion = new Lion(200, "Lion");

            tiger.Show();
            lion.Show();
        }
    }
}