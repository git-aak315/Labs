using System;
using System.ComponentModel;
using System.Drawing;
using System.Reflection;
using System.Text.RegularExpressions;

namespace PersonLibrary
{
    /// <summary>
    /// Класс, представляющий персону и информацию о ней
    /// </summary>
    public class Person
    {
        /// <summary>
        /// Максимально возможный возраст
        /// </summary>
        public const int MaximumAge = 122;

        /// <summary>
        /// Минимально возможный возраст
        /// </summary>
        public const int MinimumAge = 0;

        //TODO: XML+
        /// <summary>
        /// Приватное строковое поле имя
        /// </summary>
        private string _name;

        //TODO: XML+
        /// <summary>
        /// Приватное строковое поле фамилия
        /// </summary>
        private string _surname;

        //TODO: XML+
        /// <summary>
        /// Приватное целочисленное поле возраст
        /// </summary>
        private int _age;

        /// <summary>
        /// Имя персоны
        /// </summary>
        public string Name
        {
            get { return _name; }
            set
            {
                string verifiedName = StringFormat.FormatName(value, "Имя");
                StringFormat.CompareLanguage(verifiedName, _surname);
                _name = verifiedName;
            }
        }

        /// <summary>
        /// Фамилия персоны
        /// </summary>
        public string Surname
        {
            get { return _surname; }
            set
            {
                string verifiedSurname =
                    StringFormat.FormatName(value, "Фамилия");
                StringFormat.CompareLanguage(verifiedSurname, _name);
                _surname = verifiedSurname;
            }
        }

        /// <summary>
        /// Возраст прсоны
        /// </summary>
        public int Age
        {
            get { return _age; }
            set
            {
                if (value > MaximumAge || value < MinimumAge)
                {
                    throw new ArgumentException(
                        $"Возраст вне допустимого диапазона " +
                        $"({MinimumAge}-{MaximumAge})");
                }
                _age = value;
            }
        }

        /// <summary>
        /// Пол персоны
        /// </summary>
        public Gender Gender { get; set; }

        /// <summary>
        /// Конструктор класса
        /// </summary>
        public Person(string name, string surname, int age, Gender gender)
        {
            Name = name;
            Surname = surname;
            Age = age;
            Gender = gender;
        }

        /// <summary>
        /// Инициализирует пустой экземпляр класса
        /// </summary>
        public Person()
        {
        }

        /// <summary>
        /// Инициализирует экземпляр класса с тестовыми данными
        /// </summary>
        public Person(bool useDefaults)
            : this("Иван", "Иванов", 30, Gender.Male)
        {
        }

        /// <summary>
        /// Возвращает строковое представление информации о человеке
        /// </summary>
        public string GetInfo()
        {
            return $"{Name}; {Surname}; {Age}; {Gender}";
        }

        /// <summary>
        /// Генерирует случайного человека для тестирования
        /// </summary>
        public static Person GetRandomPerson()
        {
            Random random = new Random();

            string[] names =
                { "Олег", "Иван", "Мария", "Вера", "Татьяна" };
            string[] surnames =
                { "Иванов", "Марьясов", "Логинова", "Петрова", "Быстрая" };

            string name = names[random.Next(names.Length)];
            string surname = surnames[random.Next(surnames.Length)];
            int age = random.Next(MinimumAge, MaximumAge);
            Gender gender = (Gender)random.Next(0, 2);

            return new Person(name, surname, age, gender);
        }
    }
}