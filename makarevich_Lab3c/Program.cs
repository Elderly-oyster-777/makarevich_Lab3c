using System;

namespace Lab3_Cycles_Enums
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Шаг 7. Циклы ===");

            Console.WriteLine("\n--- Цикл for (числа от 1 до 10) ---");
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine(i);
            }

            Console.WriteLine("\n--- Сумма чисел от 1 до 10 ---");
            int sum = 0;
            for (int i = 1; i <= 10; i++)
            {
                sum += i;
            }
            Console.WriteLine($"Сумма: {sum}");

            Console.WriteLine("\n--- Цикл do..while (10 до 1) ---");
            int i_do = 10;
            do
            {
                Console.WriteLine(i_do);
                i_do--;
            }
            while (i_do > 0);

            Console.WriteLine("\n--- Цикл while (10 до 1) ---");
            int i_while = 10;
            while (i_while > 0)
            {
                Console.WriteLine(i_while);
                i_while--;
            }

            Console.WriteLine("\n--- Разница между do..while и while ---");
            int x = -1;
            Console.WriteLine("do..while с x = -1:");
            do
            {
                Console.WriteLine(x);
                x--;
            }
            while (x > 0);

            int y = -1;
            Console.WriteLine("while с y = -1:");
            while (y > 0)
            {
                Console.WriteLine(y); 
                y--;
            }

            Console.WriteLine("\n--- Цикл foreach (строка) ---");
            foreach (char c in "Hello world")
            {
                Console.WriteLine(c);
            }

            Console.WriteLine("\n--- Операторы continue и break ---");
            for (int i = 0; i < 9; i++)
            {
                if (i == 5)
                    break;
                Console.WriteLine(i);
            }

            Console.WriteLine("\n--- Вложенные циклы (таблица умножения) ---");
            for (int i = 1; i < 10; i++)
            {
                for (int j = 1; j < 10; j++)
                {
                    Console.Write($"{i * j} \t");
                }
                Console.WriteLine();
            }

            Console.WriteLine("\n=== Шаг 8. Эхо-чат ===");
            EchoChat();

            Console.WriteLine("\n=== Шаг 9. Перечисления ===");

            DayOfWeek today = DayOfWeek.Friday;
            Console.WriteLine($"Сегодня: {today}");
            Console.WriteLine($"Числовое значение: {(int)today}");

            TaskPriority priority = TaskPriority.High;
            Console.WriteLine($"Приоритет задачи: {priority}");
            Console.WriteLine($"Числовое значение: {(int)priority}");

            DayOfWeek day = DayOfWeek.Saturday;
            switch (day)
            {
                case DayOfWeek.Saturday:
                case DayOfWeek.Sunday:
                    Console.WriteLine("Выходной!");
                    break;
                default:
                    Console.WriteLine("Будний день.");
                    break;
            }

            Console.WriteLine("\n=== Шаг 10. Мини-проект ===");
            MiniProject();

            Console.WriteLine("\n" + new string('=', 50));
            Console.WriteLine("САМОСТОЯТЕЛЬНЫЕ ЗАДАНИЯ");
            Console.WriteLine(new string('=', 50));

            Task1_TrafficLight();
            Task2_OrderStatus();
            Task3_Countdown();
            Task4_MultiplicationTable();
            Task5_RepeatPhrase();
            Task6_SquareNumbers();
            Task7_RepeatSentence();
            Task8_OnlyEvenNumbers();
            Task9_StopKeyword();
        }

        static void EchoChat()
        {
            string? input;
            Console.WriteLine("Добро пожаловать в Эхо-чат!");
            Console.WriteLine("Напиши что-нибудь (или 'выход' для завершения):");

            while (true)
            {
                Console.Write("> ");
                input = Console.ReadLine();

                if (input == null) continue;

                if (input.ToLower() == "выход")
                {
                    Console.WriteLine("До встречи!");
                    break;
                }

                Console.WriteLine($"Вы сказали: {input}");
            }
        }

        static void MiniProject()
        {
            var times = Enum.GetValues(typeof(TimeOfDay));
            var heroes = Enum.GetValues(typeof(Hero));

            for (int i = 0; i < times.Length; i++)
            {
                TimeOfDay time = (TimeOfDay)times.GetValue(i);
                Console.WriteLine($"\nВремя сейчас: {time}");

                for (int j = 0; j < heroes.Length; j++)
                {
                    Hero h = (Hero)heroes.GetValue(j);
                    Console.Write($"{h} – ");

                    switch (time)
                    {
                        case TimeOfDay.Утро:
                            Console.WriteLine(h switch
                            {
                                Hero.воин => "делает зарядку ⚔️ мечом",
                                Hero.маг => "заваривает зелья",
                                Hero.вор => "крадётся по базару",
                                _ => "ничего не делает"
                            });
                            break;
                        case TimeOfDay.День:
                            Console.WriteLine(h switch
                            {
                                Hero.воин => "тренируется на арене",
                                Hero.маг => "изучает древние книги",
                                Hero.вор => "прячется в тенях",
                                _ => "ничего не делает"
                            });
                            break;
                        case TimeOfDay.Вечер:
                            Console.WriteLine(h switch
                            {
                                Hero.воин => "ест мясо у костра",
                                Hero.маг => "создаёт магический щит",
                                Hero.вор => "планирует налёт",
                                _ => "ничего не делает"
                            });
                            break;
                        case TimeOfDay.Ночь:
                            Console.WriteLine(h switch
                            {
                                Hero.воин => "спит в палатке",
                                Hero.маг => "медитирует под луной",
                                Hero.вор => "лезет в чужой дом",
                                _ => "ничего не делает"
                            });
                            break;
                    }
                }
            }
        }

        enum Hero { воин, маг, вор }
        enum TimeOfDay { Утро, День, Вечер, Ночь }

        enum DayOfWeek
        {
            Monday, 
            Tuesday, 
            Wednesday,
            Thursday, 
            Friday,  
            Saturday, 
            Sunday   
        }

        enum TaskPriority
        {
            Low = 1,
            Medium = 2,
            High = 3
        }

        static void Task1_TrafficLight()
        {
            Console.WriteLine("\n--- Задание 1. Цвета светофора ---");

            TrafficLight current = TrafficLight.Green;
            TrafficLight next = GetNextTrafficLight(current);

            Console.WriteLine($"Текущий свет: {current}");
            Console.WriteLine($"Следующий свет: {next}");
        }

        enum TrafficLight { Red, Yellow, Green }

        static TrafficLight GetNextTrafficLight(TrafficLight current)
        {
            return current switch
            {
                TrafficLight.Red => TrafficLight.Yellow,
                TrafficLight.Yellow => TrafficLight.Green,
                TrafficLight.Green => TrafficLight.Red,
                _ => TrafficLight.Red
            };
        }

        static void Task2_OrderStatus()
        {
            Console.WriteLine("\n--- Задание 2. Статус заказа ---");

            OrderStatus status1 = OrderStatus.New;
            OrderStatus status2 = OrderStatus.Shipped;

            Console.WriteLine($"Статус {status1}: Можно отменить? {CanCancelOrder(status1)}");
            Console.WriteLine($"Статус {status2}: Можно отменить? {CanCancelOrder(status2)}");
        }

        enum OrderStatus { New, Processing, Shipped, Delivered }

        static bool CanCancelOrder(OrderStatus status)
        {
            return status == OrderStatus.New || status == OrderStatus.Processing;
        }

        static void Task3_Countdown()
        {
            Console.WriteLine("\n--- Задание 3. Обратный отсчёт ---");

            for (int i = 10; i >= 1; i--)
            {
                Console.WriteLine(i);
            }
        }

        static void Task4_MultiplicationTable()
        {
            Console.WriteLine("\n--- Задание 4. Таблица умножения ---");

            int number = 5;
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"{number} × {i} = {number * i}");
            }
        }

        static void Task5_RepeatPhrase()
        {
            Console.WriteLine("\n--- Задание 5. Одна ошибка и ты ошибся ---");

            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine("Запомни: всего одна ошибка и ты ошибся.");
            }
        }

        static void Task6_SquareNumbers()
        {
            Console.WriteLine("\n--- Задание 6. Квадрат числа ---");

            Console.Write("Введите натуральное число n: ");
            int n = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i <= n; i++)
            {
                Console.WriteLine($"Квадрат числа {i} равен {i * i}");
            }
        }

        static void Task7_RepeatSentence()
        {
            Console.WriteLine("\n--- Задание 7: Повторяй за мной ---");

            Console.Write("Введите предложение: ");
            string sentence = Console.ReadLine() ?? "";

            Console.Write("Введите количество повторений: ");
            int count = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine(sentence);
            }
        }

        static void Task8_OnlyEvenNumbers()
        {
            Console.WriteLine("\n--- Задание 8: Only even numbers ---");

            Console.WriteLine("Введите 10 целых чисел:");
            bool allEven = true;

            for (int i = 0; i < 10; i++)
            {
                Console.Write($"Число {i + 1}: ");
                int number = Convert.ToInt32(Console.ReadLine());

                if (number % 2 != 0)
                {
                    allEven = false;
                }
            }

            Console.WriteLine(allEven ? "YES" : "NO");
        }

        static void Task9_StopKeyword()
        {
            Console.WriteLine("\n--- Задание 9: Ключевое слово «Стоп» ---");

            Console.WriteLine("Добро пожаловать на стрельбище!");
            Console.WriteLine("Введите 'Стоп', чтобы завершить стрельбу.");

            int shotsFired = 0;

            for (int i = 1; ; i++)
            {
                Console.Write("Нажмите Enter для выстрела: ");
                string input = Console.ReadLine() ?? "";

                if (input.ToLower() == "стоп")
                {
                    break;
                }

                Console.WriteLine("Выстрел совершен.");
                shotsFired++;
            }

            Console.WriteLine($"Стрельба завершена.");
            Console.WriteLine($"Израсходовано боеприпасов: {shotsFired}");
        }
    }
}
