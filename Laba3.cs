using System;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        bool exitprogram = true;
        while (exitprogram)
        {
            double number;
            Console.WriteLine("Выберете \n 1.Отгадай ответ \n 2.Об авторе \n 3.Сортировка массива \n 4.Выход из программы");
            number = Chislo();
            switch (number)
            {
                case 1.0:
                    {
                        double result;
                        double a = Proverka("a");
                        double b = Proverka("b");
                        result = Function(a, b);
                        Guess(result);
                        break;
                    }
                case 2.0:
                    {
                        Author();
                        break;
                    }
                case 3.0:
                    {
                        int n = SizeMassiv();
                        int[] mass = Create(n);
                        int[] mass1 = NewMassive(mass);
                        int[] mass2 = NewMassive(mass);
                        BubbleSort(mass1);
                        InsertionSort(mass2);
                        double timeBubble = Time(mass1, 1);
                        Console.WriteLine($"Сортировка пузырьком: {timeBubble} мс");
                        double timeInsertion = Time(mass2, 2);
                        Console.WriteLine($"Сортировка вставками: {timeInsertion} мс");
                        Raznitca(timeBubble, timeInsertion);
                        Console.Write("Изначальный массив:");
                        ArrayOnTheScreen(mass);
                        Console.Write("Отсортированный массив пузырьком:");
                        ArrayOnTheScreen(mass1);
                        Console.Write("Отсортированный массив вставками:");
                        ArrayOnTheScreen(mass2);
                        break;
                    }
                case 4.0:
                    {
                        exitprogram = ExitProgram();
                        break;
                    }
            }
        }
    }

    static void BubbleSort(int[] mass) //пузырьковый метод
    {
        for (int i = 0; i < mass.Length; i++)
        {
            for (int j = 0; j < mass.Length - 1 - i; j++)
            {
                if (mass[j + 1] < mass[j])
                {
                    int helper = mass[j + 1];
                    mass[j + 1] = mass[j];
                    mass[j] = helper;
                }
            }
        }
    }

    static void InsertionSort(int[] mass)
    {
        //mass = new int[]{-11,-4,10,11,15,9,-3};
        for (int i = 1; i < mass.Length; i++)
        {
            int newnumber = mass[i];
            int j = i - 1;
            while (j >= 0 && mass[j] > newnumber)
            {
                mass[j + 1] = mass[j];
                j--;
            }
            mass[j + 1] = newnumber;
        }
    }

    static int[] NewMassive(int[] mass)
    {
        int[] mass1 = new int[mass.Length];
        for (int i = 0; i < mass.Length; i++)
        {
            mass1[i] = mass[i];
        }
        return mass1;
    }

    static int[] Create(int n)
    {
        int[] mass = new int[n];
        Random rand = new Random();
        for (int i = 0; i < n; i++)
        {
            mass[i] = rand.Next(-25, 25);
        }
        return mass;
    }

    static int SizeMassiv()
    {
        int n1 = 0;
        Console.Write("Введите размер массива:\n n = ");
        bool isNCorrect = false;
        while (!isNCorrect)
        {
            int n2 = (int)Chislo();
            if (n2 <= 0)
            {
                Console.Write("Нельзя создать массив такого размера, попробуйте снова\n n = ");
            }
            else
            {
                isNCorrect = true;
                n1 = n2;
            }
        }
        return n1;
    }

    static double Function(double a, double b)
    {
        const double PI = Math.PI;
        return Math.Round(PI * (Math.Log(Math.Pow(b, 5)) / (Math.Sin(a) + 1)), 2);
    }

    static void Author()
    {
        Console.WriteLine("Липоткина Анна \nГруппа: 6106-09.03.01D");
    }

    static void ArrayOnTheScreen(int[] mass)
    {
        if (mass.Length < 11)
        {
            Console.Write("{");
            for (int i = 0; i < mass.Length; i++)
            {
                Console.Write(mass[i]);
                if (i < mass.Length - 1)
                {
                    Console.Write(",");
                }
                else
                {
                    Console.WriteLine("}");
                }
            }
        }
        else
        {
            Console.WriteLine("Массивы не могут быть выведены на экран, так как длина массива больше 10");
        }
    }

    static void Raznitca(double timeBubble, double timeInsertion)
    {
        if (timeBubble > timeInsertion)
        {
            Console.WriteLine($"Сортировка вставками быстрее на {timeBubble - timeInsertion} мс");
        }
        else if (timeBubble < timeInsertion)
        {
            Console.WriteLine($"Сортировка пузырьком быстрее на {timeInsertion - timeBubble} мс");
        }
        else
        {
            Console.WriteLine("Обе сортировки затратили одинаковое время");
        }
    }

    static double Time(int[] mass, int sortMetod)
    {
        Stopwatch time = new Stopwatch();
        time.Restart();
        if (sortMetod == 1)
        {
            BubbleSort(mass);
        }
        else if (sortMetod == 2)
        {
            InsertionSort(mass);
        }
        time.Stop();
        return time.Elapsed.TotalMilliseconds;
    }

    static double Proverka(string s)
    {
        double znach = 0;
        bool isCorrect = false;
        while (!isCorrect)
        {
            double a = 0, b = 0;
            switch (s)
            {
                case "a":
                    {
                        Console.WriteLine("Введите значение числа a в радианах:");
                        a = Chislo();
                        if (Math.Sin(a) + 1 < 1e-2)
                        {
                            Console.WriteLine("Значение \"a\" не подходит под условие, попробуйте снова:");
                        }
                        else
                        {
                            znach = a;
                            isCorrect = true;
                        }
                        break;
                    }
                case "b":
                    {
                        Console.WriteLine("Введите значение числа b:");
                        b =Chislo();
                        if (b <= 0)
                        {
                            Console.WriteLine("Значение \"b\" не подходит под условие, попробуйте снова:");
                        }
                        else
                        {
                            znach = b;
                            isCorrect = true;
                        }
                        break;
                    }
            }
        }
        return znach;
    }

    static bool ExitProgram()
    {
        Console.Write("Вы точно хотите выйти из программы? \n д-выйти \n н-остаться \n");
        string s = Console.ReadLine();
        while (s != "д" && s != "н")
        {
            Console.Write("Введено неверное значение, попробуйте снова \n");
            s = Console.ReadLine();
        }
        if (s == "д")
        {
            return false;
        }
        return true;
    }


    static double Chislo()
    {
        double num;
        while (!double.TryParse(Console.ReadLine(), out num))
        {
            Console.WriteLine("Ошибка ввода. Введите число:");
        }
        return num;
    }


	static void Guess(double result)
    {
        double exresult;
        Console.WriteLine("Предположите ответ");
        Console.WriteLine("У вас три попытки: ");
        bool answer = true;
        int i = 1;
        while (i < 4 && answer)
        {
            Console.WriteLine("Попытка {0}", i);
            exresult = Chislo();
            if (exresult == result)
            {
                Console.WriteLine("Правильно, Ответ:" + result);
                answer = false;
            }
            else
            {
                if (i < 3)
                    Console.WriteLine("Неправильно, поробуйте снова:");
                else
                {
                    Console.WriteLine("Неправильно, ответ:" + result);
                }
            }

            i++;
        }
    }
}