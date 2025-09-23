using System;
using System.Windows;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int n = Convert.ToInt32(get_n.Text);
                Random rnd = new Random();

                double[] mas = new double[n];
                for (int i = 0; i < n; i++)
                {
                    double rand = rnd.Next(-3, 61) + rnd.NextDouble();
                    mas[i] = Math.Round(rand, 2);
                }

                // 1. Оригінальний масив
                text1.Text = string.Join(", ", mas);

                // 2. Знаходження мін і макс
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

                text2.Text = hasElements
                    ? $"Між [{minIndex}] і [{maxIndex}] → {product}"
                    : "Немає елементів між мінімумом і максимумом";

                // 3. Сортування між min і max
                if (end - start > 1)
                {
                    double[] middle = new double[end - start - 1];
                    for (int i = 0; i < middle.Length; i++)
                        middle[i] = mas[start + 1 + i];

                    Array.Sort(middle);
                    Array.Reverse(middle);

                    text3.Text = string.Join(", ", middle);
                }
                else
                {
                    text3.Text = "Немає елементів для сортування";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message);
            }
        }
    }
}
