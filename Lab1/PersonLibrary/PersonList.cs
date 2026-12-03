using System;
using System.Collections.Generic;
using System.Text;

namespace PersonLibrary
{
    /// <summary>
    /// Класс, который представляет собой коллекцию для хранения и 
    /// управления объектами
    /// </summary>
    public class PersonList
    {
        /// <summary>
        /// Начальная вместимость списка
        /// </summary>
        private const int DefaultListLength = 4;

        /// <summary>
        /// Коэффициент расширения внутреннего массива
        /// </summary>
        private const int GrowthFactor = 2;

        //TODO: XML+
        /// <summary>
        /// Внутренний массив для хранения элементов списка
        /// </summary>
        private Person[] _items;

        //TODO: XML+
        /// <summary>
        /// Внутренний счетчик текущего количества элементов в списке
        /// </summary>
        private int _count;

        /// <summary>
        /// Получает текущее количество элементов в списке
        /// </summary>
        public int Count
        {
            get { return _count; }
        }

        /// <summary>
        /// Новый пустой экземпляр класса
        /// </summary>
        public PersonList()
        {
            _items = new Person[DefaultListLength];
            _count = 0;
        }

        /// <summary>
        /// Добавляет объект в конец списка
        /// </summary>
        /// <param name="item">Добавляемый объект</param>
        public void Add(Person item)
        {
            if (_count == _items.Length)
            {
                Expand();
            }

            _items[_count] = item;
            _count++;
        }

        /// <summary>
        /// Увеличивает вместимость внутреннего массива
        /// </summary>
        private void Expand()
        {
            Person[] newItems = new Person[_items.Length * GrowthFactor];

            for (int i = 0; i < _items.Length; i++)
            {
                newItems[i] = _items[i];
            }

            _items = newItems;
        }

        /// <summary>
        /// Уменьшает вместимость внутреннего массива
        /// </summary>
        private void Shrink()
        {
            Person[] newItems = new Person[_items.Length / GrowthFactor];

            for (int i = 0; i < _items.Length; i++)
            {
                newItems[i] = _items[i];
            }

            _items = newItems;
        }

        /// <summary>
        /// Проверяет корректность указанного индекса
        /// </summary>
        /// <param name="index">Проверяемый индекс</param>
        /// <exception cref="IndexOutOfRangeException">Индекс находится вне 
        /// границ списка</exception>
        private void IndexCheck(int index)
        {
            if (index < 0 || index >= _count)
            {
                throw new IndexOutOfRangeException();
            }
        }

        /// <summary>
        /// Получает или задает элемент по указанному индексу
        /// </summary>
        /// <param name="index">Индекс элемента</param>
        /// <returns>Объект <see cref="Person"/>.</returns>
        public Person this[int index]
        {
            get
            {
                IndexCheck(index);
                return _items[index];
            }
            set
            {
                IndexCheck(index);
                _items[index] = value;
            }
        }

        /// <summary>
        /// Удаляет элемент по указанному индексу
        /// </summary>
        /// <param name="index">Индекс удаляемого элемента</param>
        public void RemoveAt(int index)
        {
            IndexCheck(index);

            for (int i = index; i < _count - 1; i++)
            {
                _items[i] = _items[i + 1];
            }

            _count--;

            if (_count == _items.Length / 2)
            {
                Shrink();
            }

            _items[_count] = null;
        }

        /// <summary>
        /// Определяет индекс указанного элемента в списке
        /// </summary>
        /// <param name="item">Искомый объект</param>
        /// <returns>Индекс элемента или -1, если элемент не найден</returns>
        public int IndexOf(Person item)
        {
            for (int i = 0; i < _count; i++)
            {
                if (_items[i] == item)
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>
        /// Очищает список
        /// </summary>
        public void Clear()
        {
            for (int i = 0; i < _count; i++)
            {
                _items[i] = null;
            }

            _count = 0;
        }

        /// <summary>
        /// Удаляет первое вхождение указанного объекта из списка
        /// </summary>
        /// <param name="item">Удаляемый объект</param>
        public void Remove(Person item)
        {
            int index = IndexOf(item);

            if (index != -1)
            {
                RemoveAt(index);
            }
        }
    }
}