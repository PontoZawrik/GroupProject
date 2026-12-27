using System.Diagnostics;

namespace GroupProject
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //===== СЛОВАРЬ =====

            //PS - Person
            //PP - Paper


            bool flag = true;
            int rows = 0, cols = 0;
            int StartTickCount, EndTickCount;
            int total = 0, remaining = 0, temp = 1;
            do
            {
                try
                {
                    string size;
                    char[] separators = { ':', '-', '.', '/', '*' };

                    flag = true;
                    Console.WriteLine("Тестовые значения: 500/500 и более(При меньших значениях тики равны ~0)");
                    Console.Write("Введите размер массива [строки/столбцы](разделители ':', '-', '.', '/', '*'): ");
                    size = Console.ReadLine();

                    if (string.IsNullOrEmpty(size))
                    {
                        throw new ArgumentNullException("Размер массива не может быть равен null.\n");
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

                    total = rows * cols;//общее количество ячеек массива

                    //====== Инициализация массивов ======

                    //Ступенчатый массив
                    Person[][] JaggedPS = new Person[rows][];
                    remaining = total;
                    temp = 1;
                    for (int i = 0; i < rows; i++)
                    {
                        if (i == (rows - 1))
                        {
                            JaggedPS[i] = new Person[remaining];
                            break;
                        }

                        int maxLen = remaining - (rows - i - 1);
                        int len = Math.Min(temp, maxLen);

                        JaggedPS[i] = new Person[len];
                        remaining -= len;
                        temp = remaining / 2;
                        if (temp < 1) temp = 1;
                    }

                    for (int i = 0; i < rows; i++)
                    {
                        for (int j = 0; j < JaggedPS[i].Length; j++)
                        {
                            JaggedPS[i][j] = new Person();
                        }
                    }

                    //двумерный массив
                    Person[,] TwoDemensionPS = new Person[rows, cols];
                    for (int i = 0; i < rows; i++)
                    {
                        for (int j = 0; j < cols; j++)
                        {
                            TwoDemensionPS[i, j] = new Person();
                        }
                    }

                    //Одномерный массив
                    Person[] OneDemensionPS = new Person[total];
                    for(int i = 0; i < total; i++) { OneDemensionPS[i] = new Person(); }


                    //====== Подсчет тиков ======

                    //Ступенчатый
                    Console.WriteLine("\n\n====== Подсчет тиков ======\n");
                    Console.WriteLine($"Количество строк: {rows}\nКоличество столбцов: {cols}\n");
                    StartTickCount = Environment.TickCount;
                    for (int i = 0; i < rows; i++)
                    {
                        for(int j = 0; j < JaggedPS[i].Length; j++)
                        {
                            JaggedPS[i][j].Year = 2000;
                        }
                    }
                    EndTickCount = Environment.TickCount;
                    Console.Write($"Количество тиков для ступенчатого массива: {EndTickCount - StartTickCount}\n\n");
                    StartTickCount = 0;
                    EndTickCount = 0;

                    //Двумерный
                    StartTickCount = Environment.TickCount;
                    for (int i = 0; i < rows; i++)
                    {
                        for (int j = 0; j < cols; j++)
                        {
                            TwoDemensionPS[i, j].Year = 2000;
                        }
                    }
                    EndTickCount = Environment.TickCount;
                    Console.Write($"Количество тиков для двумерного массива: {EndTickCount - StartTickCount}\n\n");
                    StartTickCount = 0;
                    EndTickCount = 0;

                    //Одномерный
                     StartTickCount = Environment.TickCount;
                    for (int i = 0; i < total; i++)
                    {
                        OneDemensionPS[i].Year = 2000;
                    }
                    EndTickCount = Environment.TickCount;
                    Console.Write($"Количество тиков для одномерного массива: {EndTickCount - StartTickCount}\n\n");
                    StartTickCount = 0;
                    EndTickCount = 0;
                }
                catch (ArgumentNullException e)
                {
                    Console.Write(e.Message);
                    flag = false;
                }
                catch (ArgumentException e)
                {
                    Console.Write(e.Message);
                    flag = false;
                }
                catch (FormatException e)
                {
                    Console.Write(e.Message);
                    flag = false;
                }
                catch (Exception e)
                {
                    Console.Write(e.Message);
                    flag = false;
                }

            } while (!flag);



            //========== ResearchTeam ==========
            Console.WriteLine("\n\n\n\n========== ResearchTeam ==========\n");



            //Вывод данных через ToShortString()
            ResearchTeam exTeam = new ResearchTeam();
            Console.WriteLine(exTeam.ToShortString());

            //Вывод значений индексатора
            Console.WriteLine($"isLong: {exTeam[TimeFrame.Long]}\nisYear: {exTeam[TimeFrame.Year]}\nisTwoYear: {exTeam[TimeFrame.TwoYear]}\n\n");

            //Вызов свойств
            exTeam.ResearchTopic = "ИИ в повседневной жизни";
            exTeam.OrgName = "Anthropis";
            exTeam.RegisterNumber = 1;
            exTeam.ResearchDuration = TimeFrame.Year;
            exTeam.PublishList = new List<Paper>()
            {
                new Paper("Month 1 Week 1", new Person("Albert", "Nishtain", new DateTime(1999, 10, 23)), new DateTime(2026, 12, 1)),
                new Paper("Month 1 Week 2", new Person("Albert", "Nishtain", new DateTime(1999, 10, 23)), new DateTime(2026, 12, 8)),
                new Paper("Month 1 Week 3", new Person("Albert", "Nishtain", new DateTime(1999, 10, 23)), new DateTime(2026, 12, 15)),
                new Paper("Month 1 Week 4", new Person("Albert", "Nishtain", new DateTime(1999, 10, 23)), new DateTime(2026, 12, 22)),
            };
            Paper? latest = exTeam.LatestPaper;

            Console.WriteLine(exTeam + $"\n\nLatest publication: {(latest == null? "None" : latest)}\n\n\n");

            //Добавление публикаций
            exTeam.AddPapers(
                new Paper("Month 2 Week 1", new Person("Albert", "Nishtain", new DateTime(1999, 10, 23)), new DateTime(2027, 1, 1)),
                new Paper("Month 2 Week 2", new Person("Albert", "Nishtain", new DateTime(1999, 10, 23)), new DateTime(2027, 1, 8)),
                new Paper("Month 2 Week 3", new Person("Albert", "Nishtain", new DateTime(1999, 10, 23)), new DateTime(2027, 1, 15)),
                new Paper("Month 2 Week 4", new Person("Albert", "Nishtain", new DateTime(1999, 10, 23)), new DateTime(2027, 1, 22))
                );

            latest = exTeam.LatestPaper;
            Console.WriteLine(exTeam + $"\n\nLatest publication: {latest}\n\n\n");


            //====== Инициализация массивов ======


            //Ступенчатый массив
            Paper[][] JaggedPP = new Paper[rows][];
            remaining = total;
            temp = 1;
            for (int i = 0; i < rows; i++)
            {
                if (i == (rows - 1))
                {
                    JaggedPP[i] = new Paper[remaining];
                    break;
                }

                int maxLen = remaining - (rows - i - 1);
                int len = Math.Min(temp, maxLen);

                JaggedPP[i] = new Paper[len];
                remaining -= len;
                temp = remaining / 2;
                if (temp < 1) temp = 1;
            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < JaggedPP[i].Length; j++)
                {
                    JaggedPP[i][j] = new Paper();
                }
            }

            //двумерный массив
            Paper[,] TwoDemensionPP = new Paper[rows, cols];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    TwoDemensionPP[i, j] = new Paper();
                }
            }

            //Одномерный массив
            Paper[] OneDemensionPP = new Paper[total];
            for (int i = 0; i < total; i++) { OneDemensionPP[i] = new Paper(); }


            //====== Подсчет миллисекунд ======


            Console.WriteLine("\n\n====== Подсчет миллисекунд ======(Используются размеры массивов из ранней части программы)\n");


            //Ступенчатый
            Console.WriteLine($"Количество строк: {rows}\nКоличество столбцов: {cols}\n");
            var MSCountJagged = Stopwatch.StartNew();
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < JaggedPP[i].Length; j++)
                {
                    JaggedPP[i][j].Title = "Unknown";
                }
            }
            MSCountJagged.Stop();
            Console.Write($"Количество миллисекунд для ступенчатого массива: {MSCountJagged.Elapsed.TotalMilliseconds:f1}ms\n\n");
            StartTickCount = 0;
            EndTickCount = 0;

            //Двумерный
            var MSCount2D = Stopwatch.StartNew();
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    TwoDemensionPP[i, j].Title = "Unknown";
                }
            }
            MSCount2D.Stop();
            Console.Write($"Количество миллисекунд для двумерного массива: {MSCount2D.Elapsed.TotalMilliseconds:f1}ms\n\n");
            StartTickCount = 0;
            EndTickCount = 0;

            //Одномерный
            var MSCount1D = Stopwatch.StartNew();
            for (int i = 0; i < total; i++)
            {
                OneDemensionPP[i].Title = "Unknown";
            }
            MSCount1D.Stop();
            Console.Write($"Количество миллисекунд для одномерного массива: {MSCount1D.Elapsed.TotalMilliseconds:f1}ms\n\n");
            StartTickCount = 0;
            EndTickCount = 0;
        }
    }
}