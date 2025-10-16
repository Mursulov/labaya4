using System;
using MyLibrary;

namespace DemoApp
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Matrix & Car demo\n");

            RunMatrixDemo();
            RunCarDemo();
        }

        static void RunMatrixDemo()
        {
            Console.Write("Rows: "); int m = int.Parse(Console.ReadLine() ?? "3");
            Console.Write("Cols: "); int n = int.Parse(Console.ReadLine() ?? "3");
            Console.Write("Min value: "); int min = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("Max value: "); int max = int.Parse(Console.ReadLine() ?? "10");

            var rnd = new Random();
            var A = new MyMatrix(m, n); var B = new MyMatrix(m, n);
            A.FillRandom(min, max, rnd); B.FillRandom(min, max, rnd);

            Console.WriteLine("\nMatrix A:\n" + A);
            Console.WriteLine("Matrix B:\n" + B);
            Console.WriteLine("A + B:\n" + (A + B));
            Console.WriteLine("A - B:\n" + (A - B));
            Console.WriteLine("A * 2:\n" + (A * 2));
            Console.WriteLine("A / 2:\n" + (A / 2));
        }

        static void RunCarDemo()
        {
            var cars = new[]
            {
                new Car("Audi", 2016, 240),
                new Car("BMW", 2018, 250),
                new Car("Lada", 2005, 160),
                new Car("Tesla", 2020, 260)
            };

            Console.WriteLine("\nOriginal cars:");
            foreach (var c in cars) Console.WriteLine(c);

            Array.Sort(cars, new CarComparer(SortBy.Name));
            Console.WriteLine("\nSorted by name:");
            foreach (var c in cars) Console.WriteLine(c);

            Array.Sort(cars, new CarComparer(SortBy.Year));
            Console.WriteLine("\nSorted by year:");
            foreach (var c in cars) Console.WriteLine(c);

            var catalog = new CarCatalog(cars);
            Console.WriteLine("\nCars (reversed):");
            foreach (var c in catalog.Reverse()) Console.WriteLine(c);

            Console.Write("\nFilter min year: ");
            int y = int.Parse(Console.ReadLine() ?? "2010");
            foreach (var c in catalog.FilterByYear(y)) Console.WriteLine(c);
        }
    }
}
