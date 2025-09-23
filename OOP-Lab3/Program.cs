using System;

namespace Program
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введіть число n");
            int n = Convert.ToInt32(Console.ReadLine());
            Random rnd = new Random();

            double[] mas = new double[n];

            for (int i = 0; i < n; i++)
            {
                double rand = rnd.Next(-3, 61) + rnd.NextDouble();
                mas[i] = Math.Round(rand, 2);
            }

            Console.WriteLine("Оригінальний масив:");
            Console.WriteLine(string.Join(", ", mas));

            int minIndex = 0;
            int maxIndex = 0;

            for (int i = 1; i < mas.Length; i++)
            {
                if (mas[i] < mas[minIndex])
                    minIndex = i;

                if (mas[i] > mas[maxIndex])
                    maxIndex = i;
            }

            int start = Math.Min(minIndex, maxIndex);
            int end = Math.Max(minIndex, maxIndex);

            long product = 1;
            bool hasElements = false;
            for (int i = start + 1; i < end; i++)
            {
                product *= i;
                hasElements = true;
            }

            if (hasElements)
            {
                Console.WriteLine($"Добуток індексів між мінімумом ({minIndex}) і максимумом ({maxIndex}): {product}");
            }
            else
            {
                Console.WriteLine("Між мінімумом і максимумом немає індексів.");
            }
                

            if (end - start > 1)
            {
                double[] middle = new double[end - start - 1];

                for (int i = 0; i < middle.Length; i++)
                {
                    middle[i] = mas[start + 1 + i];
                }

                Array.Sort(middle);
                Array.Reverse(middle);

                for (int i = 0; i < middle.Length; i++)
                {
                    mas[start + 1 + i] = middle[i];
                }

                Console.WriteLine("Відсортований фрагмент між мінімумом і максимумом: ");
                Console.WriteLine(string.Join(", ", middle));
            }
            else
            {
                Console.WriteLine("Немає елементів для сортування між мінімумом і максимумом. ");
            }
        }
    }
}
