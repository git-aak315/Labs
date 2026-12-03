using PersonLibrary;
using System;
using System.Reflection;

//TODO: XML+
/// <summary>
/// Класс для демонстрации  работы классов Person и PersonList,
/// выполняет последовательностью выполнения программы
/// </summary>
internal class Program
{
    //TODO: XML+
    /// <summary>
    /// Точка входа в программу
    /// </summary>
    /// <param name="args">Аргументы командной строки</param>
    private static void Main(string[] args)
    {

        Person person1 = new Person(true);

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

        Console.WriteLine("Нажмите любую клавишу для " +
            "отображения списков...");
        Console.ReadKey();
        Console.Clear();

        Console.WriteLine("Первый список (" + firstList.Count + " чел.):");
        PrintListInfo(firstList);

        Console.WriteLine("\nВторой список " +
            "(" + secondList.Count + " чел.):");
        PrintListInfo(secondList);

        Console.WriteLine("\nНажмите любую клавишу для " +
            "добавления в 1-й список...");
        Console.ReadKey();
        Console.Clear();

        Person person7 = new Person("Тест", "Тестова", 67, Gender.Female);
        firstList.Add(person7);

        Console.WriteLine("Добавлен человек: " + person7.GetInfo());
        Console.WriteLine("\nНовый состав первого списка:");
        PrintListInfo(firstList);

        Console.WriteLine("\nНажмите любую клавишу для " +
            "копирования человека...");
        Console.ReadKey();
        Console.Clear();

        //TODO: comments+
        secondList.Add(firstList[1]);

        Console.WriteLine("Проверка копирования " +
            "(один и тот же человек в обоих списках):");
        Console.WriteLine("Первый список:");
        PrintListInfo(firstList);
        Console.WriteLine("\nВторой список:");
        PrintListInfo(secondList);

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

        Console.WriteLine("\nНажмите любую клавишу " +
            "для очистки 2-го списка...");
        Console.ReadKey();
        Console.Clear();

        secondList.Clear();

        Console.WriteLine("Проверка очистки второго списка:");
        Console.WriteLine("Количество человек во 2-м списке: "
            + secondList.Count);

        Console.WriteLine("\nСоздание новой персоны ");
        Person manualPerson = ReadPersonFromConsole();
        Console.WriteLine("\nВы успешно создали: " + manualPerson.GetInfo());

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
                //TODO: switch-case +
                switch (input)
                {
                case "0":
                {
                    tempPerson.Gender = Gender.Male;
                    break;
                }

                case "1":
                {
                    tempPerson.Gender = Gender.Female;
                    break;
                }

                default:
                {
                    throw new ArgumentException(
                        "Введите корректное число (0 или 1)");
                }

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
                return;
            }
            catch (Exception ex) when
            (ex is ArgumentException || ex is FormatException)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
}