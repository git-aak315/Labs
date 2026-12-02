using PersonLibrary;
/// <summary>
/// Пространство имен нашей библиотеки
/// <summary>

namespace PersonLibrary
{
    /// <summary>
    /// Класс, в котором хранятся данные о персоне
    /// </summary>
    public class Person
    {
        /// <summary>
        /// Приватные переменные для ограничения доступа к данным нашего объекта
        /// </summary>
        private string _name;
        private string _surname;
        private int _age;

        /// <summary>
        /// Публичные переменные для проверки и связи с приватными
        /// </summary>
        public string Name
        {
            get
            {
                return _name;
            }

            set
            {
                _name = value;
            }
        }

        public string Surname
        {
            get
            {
                return _surname;
            }
            set
            {
                _surname = value;
            }
        }

        public int Age
        {
            get
            {
                return _age;
            }
            set
            {
                _age = value;
            }
        }

        public Gender Gender { get; set; }
        /// <summary>
        /// Конструктор класса, собирает информацию о персоне
        /// </summary>
        /// <param name="name"></param>
        /// <param name="surname"></param>
        /// <param name="age"></param>
        /// <param name="gender"></param>
        public Person(string name, string surname, int age, Gender gender)
        {
            Name = name;
            Surname = surname;
            Age = age;
            Gender = gender;
        }
    }
}