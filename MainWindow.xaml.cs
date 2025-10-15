using System;
using System.Windows;
using System.Windows.Controls;

namespace _01._02.TREUG
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            
        }

        private void Result_Click(object sender, RoutedEventArgs e)
        {
            int sideA, sideB, sideC;
            try
            {
                 sideA = int.Parse(a.Text);
                 sideB = int.Parse(b.Text);
                 sideC = int.Parse(c.Text);

               
            }
            catch (FormatException)
            {
                MessageBox.Show("Bведите целые числа!", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Проверка на положительные значения
            if (sideA <= 0 || sideB <= 0 || sideC <= 0)
            {
                MessageBox.Show("Ошибка: длины сторон должны быть положительными числами!", "Ошибка ввода",
                              MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Проверка неравенства треугольника
            if (sideA + sideB <= sideC || sideA + sideC <= sideB || sideB + sideC <= sideA)
            {
                MessageBox.Show("Ошибка: такого треугольника не существует!\n" +
                              "Сумма любых двух сторон должна быть больше третьей стороны.",
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Определение типа треугольника
            string triangleType;

            if (sideA == sideB && sideB == sideC)
            {
                triangleType = "Равносторонний треугольник";
            }
            else if (sideA == sideB || sideA == sideC || sideB == sideC)
            {
                triangleType = "Равнобедренный треугольник";
            }
            else
            {
                triangleType = "Разносторонний треугольник";
            }

            // Вывод результата в MessageBox
            MessageBox.Show($"Тип треугольника: {triangleType}\n",
                          "Результат проверки",
                          MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}