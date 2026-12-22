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
                    char[] ceparators = { ':', '-', '.', '/', '*' };
                    int rows = 0, cols = 0;


                    flag = true;
                    Console.Write("Введите размер массива [строки:столбцы]: ");
                    size = Console.ReadLine();

                    if (string.IsNullOrEmpty(size))
                    {
                        throw new ArgumentException("Размер массива не может быть равен null.\n");
                    }
                    if (size.IndexOfAny(ceparators) < 0) throw new FormatException("При указании размера обязан быть разделитель ':'.\n");


                    size = size.Trim();
                    int divider = size.IndexOfAny(ceparators);

                    //Разделение строки на размер массивов
                    if (!int.TryParse(size.Substring(0, divider), out rows))
                    {
                        throw new ArgumentException("Не удалось преобразовать в число.\n");
                    }
                    if (!int.TryParse(size.Substring(divider + 1, size.Length - divider - 1), out cols))
                    {
                        throw new ArgumentException("Не удалось преобразовать в число.\n");
                    }

                    if (rows == 0 || cols == 0)
                    {
                        Console.Write("Количество строк или столбцов массива не могут быть равен нулю.\n");
                    }

                    int total = rows * cols;

                    int[][] mass = new int[rows][];
                    int remaining = total;
                    int temp = 1;
                    for (int i = 0; i < rows; i++)
                    {
                        if (i == (rows - 1))
                        {
                            mass[i] = new int[remaining];
                            break;
                        }

                        int maxLen = remaining - (rows - i - 1);
                        int len = Math.Min(temp, maxLen);

                        mass[i] = new int[len];
                        remaining -= len;
                        temp = remaining / 2;
                        if (temp < 1) temp = 1;
                    }

                    Console.Write($"Размеры\n{rows}\n{cols}\nСтроки ступенчатого\n");
                    foreach (int[] i in mass) { Console.WriteLine(i.Length); }

                }
                catch (Exception e)
                {
                    Console.Write(e.Message);
                    flag = !flag;
                }
            } while (!flag);
        }
    }
}
