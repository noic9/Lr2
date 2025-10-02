namespace Lr2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            int x, y, radius;
            Console.Write("Введіть x для кола: ");

            while (!int.TryParse(Console.ReadLine(), out x))
            { Console.Write("Помилка! Введіть ціле число для x: "); }
            Console.Write("Введіть y для кола: ");
            while (!int.TryParse(Console.ReadLine(), out y))
            {  Console.Write("Помилка! Введіть ціле число для y: "); }
            Console.Write("Введіть радіус для кола: ");
            while (!int.TryParse(Console.ReadLine(), out radius))
            {  Console.Write("Помилка! Введіть ціле число для радіусу: "); }

            try
            {
                Circle circle = new Circle(radius, x, y);
                circle.PrintInfo();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Помилка: " + ex.Message);
            }
        }
    }


    class Circle
    {
        private double radius;
        private double x;
        private double y;

        public Circle(double radius, double x, double y)
        {
            if (radius <= 0)
            {
                throw new ArgumentException("Радіус повинен бути більше 0!");
            }
            this.radius = radius;
            this.x = x;
            this.y = y;
        }
        public double GetArea()
        {
            return Math.PI * radius * radius;
        }
        public void PrintInfo()
        {
            Console.WriteLine($"Коло з центром у точці ({x}, {y}) та радіусом {radius}");
            Console.WriteLine($"Площа кола = {GetArea():F2}");
        }
    }
}
