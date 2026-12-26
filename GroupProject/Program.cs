namespace GroupProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool flag = true;
            do
            {
                try
                {
                    string size;
                    char[] separators = { ':', '-', '.', '/', '*' };
                    int rows = 0, cols = 0;

                    flag = true;
                    Console.WriteLine("Тестовые значения: 500/500 и более(При меньших значениях тики равны ~0)");
                    Console.Write("Введите размер массива [строки/столбцы](разделители ':', '-', '.', '/', '*'): ");
                    size = Console.ReadLine();

                    if (string.IsNullOrEmpty(size))
                    {
                        throw new ArgumentException("Размер массива не может быть равен null.\n");
                    }
                    if (size.IndexOfAny(separators) < 0) throw new FormatException("При указании размера обязан быть разделитель ':', '-', '.', '/', '*'.\n");


                    size = size.Trim();
                    int divider = size.IndexOfAny(separators);

                    //Разделение строки на размер массивов
                    if (!int.TryParse(size.Substring(0, divider), out rows))
                    {
                        throw new ArgumentException("Не удалось преобразовать в число.\n");
                    }
                    if (!int.TryParse(size.Substring(divider + 1, size.Length - divider - 1), out cols))
                    {
                        throw new ArgumentException("Не удалось преобразовать в число.\n");
                    }

                    if (rows <= 0 || cols <= 0)
                    {
                        throw new ArgumentException("Количество строк или столбцов массива не могут быть равен нулю и меньше.\n");
                    }

                    int total = rows * cols;//общее количество ячеек массива

                    //====== Инициализация массивов ======

                    //Ступенчатый массив
                    Person[][] Jagged = new Person[rows][];
                    int remaining = total;
                    int temp = 1;
                    for (int i = 0; i < rows; i++)
                    {
                        if (i == (rows - 1))
                        {
                            Jagged[i] = new Person[remaining];
                            break;
                        }

                        int maxLen = remaining - (rows - i - 1);
                        int len = Math.Min(temp, maxLen);

                        Jagged[i] = new Person[len];
                        remaining -= len;
                        temp = remaining / 2;
                        if (temp < 1) temp = 1;
                    }

                    for (int i = 0; i < rows; i++)
                    {
                        for (int j = 0; j < Jagged[i].Length; j++)
                        {
                            Jagged[i][j] = new Person();
                        }
                    }

                    //двумерный массив
                    Person[,] TwoDemension = new Person[rows, cols];
                    for (int i = 0; i < rows; i++)
                    {
                        for (int j = 0; j < cols; j++)
                        {
                            TwoDemension[i, j] = new Person();
                        }
                    }

                    //Одномерный массив
                    Person[] OneDemension = new Person[total];
                    for(int i = 0; i < total; i++) { OneDemension[i] = new Person(); }


                    //====== Подсчет тиков ======

                    //Ступенчатый
                    Console.WriteLine("\n\n====== Подсчет тиков ======\n");
                    Console.WriteLine($"Количество строк: {rows}\nКоличество столбцов: {cols}\n");
                    int StartTCJagged = Environment.TickCount;
                    for (int i = 0; i < rows; i++)
                    {
                        for(int j = 0; j < Jagged[i].Length; j++)
                        {
                            Jagged[i][j].Year = 2000;
                        }
                    }
                    int EndTCJagged = Environment.TickCount;
                    Console.Write($"Количество тиков для ступенчатого массива: {EndTCJagged - StartTCJagged}\n\n");

                    //Двумерный
                    int StartTCTwoDemension = Environment.TickCount;
                    for (int i = 0; i < rows; i++)
                    {
                        for (int j = 0; j < cols; j++)
                        {
                            TwoDemension[i, j].Year = 2000;
                        }
                    }
                    int EndTCTwoDemension = Environment.TickCount;
                    Console.Write($"Количество тиков для двумерного массива: {EndTCTwoDemension - StartTCTwoDemension}\n\n");

                    //Одномерный
                    int StartTCOneDemension = Environment.TickCount;
                    for (int i = 0; i < total; i++)
                    {
                        OneDemension[i].Year = 2000;
                    }
                    int EndTCOneDemension = Environment.TickCount;
                    Console.Write($"Количество тиков для одномерного массива: {EndTCOneDemension - StartTCOneDemension}");
                }
                catch (Exception e)
                {
                    Console.Write(e.Message);
                    flag = false;
                }

            } while (!flag);
        }
    }
}
