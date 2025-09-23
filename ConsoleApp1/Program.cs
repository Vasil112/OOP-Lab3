namespace Lab_3_2
{
    class Lab_3_2
    {
        static void Main(string[] args)
        {
            Console.Write("Введіть кількість рядків (n): ");
            int n = int.Parse(Console.ReadLine());

            Console.Write("Введіть кількість стовпців (m): ");
            int m = int.Parse(Console.ReadLine());

            Random rnd = new Random();
            double[,] mas = new double[n, m];

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    double val = rnd.NextDouble() * (53.36 + 15.62) - 15.62;
                    mas[i, j] = Math.Round(val, 2);
                }
            }

            Console.WriteLine("\nПочатковий масив:");
            PrintMatrix(mas);

            int countNoPositive = 0;
            for (int i = 0; i < n; i++)
            {
                bool hasPositive = false;
                for (int j = 0; j < m; j++)
                {
                    if (mas[i, j] > 0)
                    {
                        hasPositive = true;
                        break;
                    }
                }
                if (!hasPositive) countNoPositive++;
            }

            Console.WriteLine($"\nКількість рядків без додатних елементів: {countNoPositive}");


            double[] colSums = new double[m];
            for (int j = 0; j < m; j++)
            {
                double sum = 0;
                for (int i = 0; i < n; i++)
                {
                    if (mas[i, j] > 0)
                        sum += Math.Abs(mas[i, j]);
                }
                colSums[j] = sum;
            }

            for (int j = 0; j < m - 1; j++)
            {
                for (int k = j + 1; k < m; k++)
                {
                    if (colSums[j] < colSums[k])
                    {

                        double tempSum = colSums[j];
                        colSums[j] = colSums[k];
                        colSums[k] = tempSum;

                        for (int i = 0; i < n; i++)
                        {
                            double tempVal = mas[i, j];
                            mas[i, j] = mas[i, k];
                            mas[i, k] = tempVal;
                        }
                    }
                }
            }

            Console.WriteLine("\nМасив після перестановки стовпців:");
            PrintMatrix(mas);
        }

        static void PrintMatrix(double[,] matrix)
        {
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    Console.Write($"{matrix[i, j],8:F2} ");
                }
                Console.WriteLine();
            }
        }
    }
}
