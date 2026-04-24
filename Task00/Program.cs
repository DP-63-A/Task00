using System.Security.Cryptography;

namespace Task00
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string path = @"C:\Users\morji\source\repos\Task00\Task00\input.txt";

            string content = File.ReadAllText(path);
            string[] parts = content.Split(
                new char[] { ' ', '\n', '\r', '\t' },
                StringSplitOptions.RemoveEmptyEntries
            );

            double[] numbers = new double[parts.Length];
            for (int i = 0; i < parts.Length; i++)
            {
                numbers[i] = double.Parse(parts[i]);
            }

            Point[] vertices = new Point[5];
            for (int i = 0; i < 5; i++)
            {
                vertices[i] = new Point(numbers[i * 2], numbers[i * 2 + 1]);
            }
            Point target = new Point(numbers[10], numbers[11]);

            int pos = 0;
            int neg = 0;

            for (int i = 0; i < 5; i++)
            {
                Point p1 = vertices[i];
                Point p2 = vertices[(i + 1) % 5];
                double z = GetSide(p1, p2, target);

                if (z > 0)
                {
                    pos++;
                }
                else if (z < 0)
                {
                    neg++;
                }

            }

            if (pos == 0 || neg == 0)
            {
                Console.WriteLine("Yes!");
            } else
            {
                Console.WriteLine("No");
            }
        }

        private static double GetSide(Point p1, Point p2, Point p_target)
        {
            double z = (p2.X - p1.X) * (p_target.Y - p1.Y) - (p2.Y - p1.Y) * (p_target.X - p1.X);
            return z;
        }

    }
}
