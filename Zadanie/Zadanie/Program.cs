using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Zadanie
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
        // Уровень 1
        //=============== ZADANIE 1 ==============
        public static void Zadanie1(TextBox textBox1, Label label3)
        {
            string[] input = textBox1.Text.Split(' ', ',');

            if (input.Length != 10)
            {
                MessageBox.Show("Не 10 цифр");
                return;
            }

            int sum = 0;

            for (int i = 0; i < 10; i++)
            {
                sum += Convert.ToInt32(input[i]);
            }

            label3.Text = sum.ToString();
        }

        //=============== ZADANIE 2 ==============
        public static void Zadanie2(TextBox textBox2, Label label4)
        {
            int n = Convert.ToInt32(textBox2.Text);

            int[] array = new int[n];
            Random rand = new Random();

            for (int i = 0; i < n; i++)
            {
                array[i] = rand.Next(1, 101);
            }

            int max = array[0];
            int min = array[0];
            int maxIndex = 0;
            int minIndex = 0;

            for (int i = 1; i < n; i++)
            {
                if (array[i] > max)
                {
                    max = array[i];
                    maxIndex = i;
                }
                if (array[i] < min)
                {
                    min = array[i];
                    minIndex = i;
                }
            }

            label4.Text = $"Максимум: {max}; Индекс: {maxIndex}\n" + $"Минимум: {min}; Индекс: {minIndex}";
        }

        //=============== ZADANIE 3 ==============
        public static void Zadanie3(Label label6)
        {
            int[] array = new int[15];
            Random rnd = new Random();
            int chetCount = 0; //четные
            int nechetCount = 0;  // нечетные

            for (int i = 0; i < 15; i++)
            {
                array[i] = rnd.Next(10, 51);
            }

            foreach (int number in array)
            {
                if (number % 2 == 0)
                    chetCount++;
                else
                    nechetCount++;
            }

            label6.Text = $"Четных: {chetCount}, Нечетных: {nechetCount}";
        }

        // =================ZADANIE 4===============
        public static void Zadanie4(TextBox textBox3, Label label9)
        {
            // Считываем 5 чисел из textBox4 (у вас в коде указан textBox3)
            string[] input = textBox3.Text.Split(' ', ',');

            if (input.Length != 5)
            {
                MessageBox.Show("Введите ровно 5 чисел");
                return;
            }

            int[] original = new int[5];
            int[] reversed = new int[5];

            for (int i = 0; i < 5; i++)
            {
                original[i] = Convert.ToInt32(input[i]);
            }

            //Обратный порядок
            for (int i = 0; i < 5; i++)
            {
                reversed[i] = original[4 - i];
            }

            label9.Text = "До: " + string.Join(" ", original) + "\n" +
                          "После: " + string.Join(" ", reversed);
        }

        // =================ZADANIE 5===============
        public static void Zadanie5(TextBox textBox4, Label label11)
        {
            // Считываем числа из textBox5 (у вас в коде указан textBox4)
            string[] input = textBox4.Text.Split(' ', ',');

            int n = input.Length;
            if (n == 0) return; // Если пусто, ничего не делаем

            int[] array = new int[n];
            for (int i = 0; i < n; i++)
            {
                array[i] = Convert.ToInt32(input[i]);
            }

            int lastElement = array[n - 1];

            for (int i = n - 1; i > 0; i--)
            {
                array[i] = array[i - 1];
            }

            array[0] = lastElement;

            label11.Text = "Сдвиг: " + string.Join(" ", array);
        }

        // =================ZADANIE 6===============
        public static void Zadanie6(TextBox textBox5, Label label13)
        {
            string[] input = textBox5.Text.Split(' ', ',');

            if (input.Length != 10)
            {
                MessageBox.Show("Введите ровно 10 чисел");
                return;
            }

            int[] numbers = new int[10];
            bool[] counted = new bool[10];
            string result = "";

            for (int i = 0; i < 10; i++)
            {
                numbers[i] = Convert.ToInt32(input[i]);
            }

            for (int i = 0; i < 10; i++)
            {
                if (counted[i]) continue;

                int count = 1;

                for (int j = i + 1; j < 10; j++)
                {
                    if (numbers[i] == numbers[j])
                    {
                        count++;
                        counted[j] = true; // Помечаем, что это число мы уже учли
                    }
                }

                result += $"Число {numbers[i]} встречается {count} раз(а)\n";
            }

            label13.Text = result;
        }
    }
}