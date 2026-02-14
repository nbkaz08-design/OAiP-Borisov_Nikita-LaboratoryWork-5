using System;
using System.Runtime.InteropServices;
class Program
{
    public class Product
    {
        public double first;
        public int second;
        
        public void Read()
        {
            Console.WriteLine("Введите цену товара");
            first = double.Parse(Console.ReadLine());
            Console.WriteLine("Введите количество товаров");
            second = int.Parse(Console.ReadLine());
        }
        public void Display()
        {
            Console.WriteLine($"Цена {first}, Количество {second}");
        }
        public double Cost()
        {
            return first * second;
        }
    }
    static void Main()
    {
        Product p = new Product();
        p.Read();
        p.Display();
        Console.WriteLine(p.Cost());
    }
}