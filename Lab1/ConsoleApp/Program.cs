using PersonLibrary;
using System;
using System.Reflection;

//TODO: XML
internal class Program
{
    //TODO: XML
    private static void Main(string[] args)
    {
        //  Создание двух списков персон по 3 человека в каждом
        Person person1 = new Person(true);
        // Конструктор с данными по умолчанию
        Person person2 = new Person("Иван", "Иванов", 18, Gender.Male);
        Person person3 = new Person("Петр", "Петров", 24, Gender.Female);

        Person person4 = new Person("Владимир", "Владимиров", 30, Gender.Male);
        Person person5 = new Person("Дмитрий", "Дмитриев", 65, Gender.Male);
        Person person6 = new Person("Николай", "Николаев", 108, Gender.Female);

        PersonList firstList = new PersonList();
        firstList.Add(person1);
        firstList.Add(person2);
        firstList.Add(person3);

        PersonList secondList = new PersonList();
        secondList.Add(person4);
        secondList.Add(person5);
        secondList.Add(person6);

        // Вывод содержимого списков на экран
        Console.WriteLine("Нажмите любую клавишу для " +
            "отображения списков...");
        Console.ReadKey();
        Console.Clear();

        Console.WriteLine("Первый список (" + firstList.Count + " чел.):");
        PrintListInfo(firstList);

        Console.WriteLine("\nВторой список " +
            "(" + secondList.Count + " чел.):");
        PrintListInfo(secondList);

        // Добавление нового человека в первый список
        Console.WriteLine("\nНажмите любую клавишу для " +
            "добавления в 1-й список...");
        Console.ReadKey();
        Console.Clear();

        Person person7 = new Person("Тест", "Тестова", 67, Gender.Female);
        firstList.Add(person7);

        Console.WriteLine("Добавлен человек: " + person7.GetInfo());
        Console.WriteLine("\nНовый состав первого списка:");
        PrintListInfo(firstList);

        // Копирование 2-го человека из 1-го списка в конец 2-го
        Console.WriteLine("\nНажмите любую клавишу для " +
            "копирования человека...");
        Console.ReadKey();
        Console.Clear();

        //TODO: comments
        secondList.Add(firstList[1]); // Копируем ссылку на объект

        Console.WriteLine("Проверка копирования " +
            "(один и тот же человек в обоих списках):");
        Console.WriteLine("Первый список:");
        PrintListInfo(firstList);
        Console.WriteLine("\nВторой список:");
        PrintListInfo(secondList);

        // Удаление 2-го человека из 1-го списка
        Console.WriteLine("\nНажмите любую клавишу " +
            "для удаления из 1-го списка...");
        Console.ReadKey();
        Console.Clear();

        firstList.RemoveAt(1);

        Console.WriteLine("Проверка удаления " +
            "(во 2-м списке человек остался):");
        Console.WriteLine("Первый список:");
        PrintListInfo(firstList);
        Console.WriteLine("\nВторой список:");
        PrintListInfo(secondList);

        // Очистка второго списка
        Console.WriteLine("\nНажмите любую клавишу " +
            "для очистки 2-го списка...");
        Console.ReadKey();
        Console.Clear();

        secondList.Clear();

        Console.WriteLine("Проверка очистки второго списка:");
        Console.WriteLine("Количество человек во 2-м списке: "
            + secondList.Count);

        // Демонстрация ввода с клавиатуры (пункт 4)
        Console.WriteLine("\nСоздание новой персоны ");
        Person manualPerson = ReadPersonFromConsole();
        Console.WriteLine("\nВы успешно создали: " + manualPerson.GetInfo());

        // Демонстрация рандома (пункт 5)
        Console.WriteLine("\nСлучайная персона ");
        Person randomPerson = Person.GetRandomPerson();
        Console.WriteLine("Сгенерирован: " + randomPerson.GetInfo());

        Console.ReadKey();
    }

    /// <summary>
    /// Выводит в консоль данные о всех персонах в списке
    /// </summary>
    /// <param name="list">Список для вывода</param>
    public static void PrintListInfo(PersonList list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            Console.WriteLine($"[{i}] {list[i].GetInfo()}");
        }
    }

    /// <summary>
    /// Считывает данные для создания новой персоны с клавиатуры
    /// </summary>
    /// <returns>Новый объект <see cref="Person"/>.</returns>
    private static Person ReadPersonFromConsole()
    {
        Person tempPerson = new Person();

        ExecuteWithValidation("Введите имя: ",
            input => tempPerson.Name = input);
        ExecuteWithValidation("Введите фамилию: ",
            input => tempPerson.Surname = input);
        ExecuteWithValidation($"Введите возраст ({Person.MinimumAge}-" +
            $"{Person.MaximumAge}): ", input => tempPerson.Age =
            int.Parse(input));

        ExecuteWithValidation("Введите пол " +
            "(0 - Мужчина, 1 - Женщина): ", input =>
            {
                //TODO: switch-case
                if (input == "0")
                {
                    tempPerson.Gender = Gender.Male;
                }
                else if (input == "1")
                {
                    tempPerson.Gender = Gender.Female;
                }
                else
                {
                    throw new ArgumentException
                    ("Введите корректное число (0 или 1)");
                }
            });

        return tempPerson;
    }

    /// <summary>
    /// Запрашивает ввод у пользователя до тех пор, 
    /// пока данные не пройдут валидацию
    /// </summary>
    private static void ExecuteWithValidation
        (string message, Action<string> action)
    {
        while (true)
        {
            Console.Write(message);

            try
            {
                string input = Console.ReadLine() ?? string.Empty;
                action(input);
                // Если ошибки нет, выходим из цикла
                return;
            }
            catch (Exception ex) when
            (ex is ArgumentException || ex is FormatException)
            {
                // Ловим только ошибки валидации данных
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
}