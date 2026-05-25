using System;
using System.Collections;
using System.Collections.Generic;

// Узел двунаправленного списка
public class DoubleNode<T>
{
    public T Data { get; set; }
    public DoubleNode<T> Next { get; set; }
    public DoubleNode<T> Previous { get; set; } // предыдущий

    public DoubleNode(T data)
    {
        Data = data;
        Next = null;
        Previous = null;
    }
}

// Двунаправленный список 
public class DoublyLinkedList<T> : IEnumerable<T>
{
    private DoubleNode<T> head;
    private DoubleNode<T> tail;
    private int count;

    public int Count => count;
   

    // 1. Добавление элемента в конец списка
    public void Add(T data)
    {
        DoubleNode<T> newNode = new DoubleNode<T>(data);

        if (head == null)
        {
            head = newNode;
            tail = newNode;
        }
        else
        {
            tail.Next = newNode;
            newNode.Previous = tail;
            tail = newNode;
        }
        count++;
    }

    // 2. Добавление элемента в начало списка
    public void AddFirst(T data)
    {
        DoubleNode<T> newNode = new DoubleNode<T>(data);

        if (head == null)
        {
            head = newNode;
            tail = newNode;
        }
        else
        {
            newNode.Next = head;
            head.Previous = newNode;
            head = newNode;
        }
        count++;
    }

    // 3. Удаление элемента по его значению (первое вхождение)
    public bool Remove(T data)
    {
        if (head == null) return false;

        DoubleNode<T> current = head;

        while (current != null)
        {
            if (current.Data.Equals(data))
            {
                // Если удаляем не первый элемент
                if (current.Previous != null)
                    current.Previous.Next = current.Next;
                else
                    head = current.Next;

                // Если удаляем не последний элемент
                if (current.Next != null)
                    current.Next.Previous = current.Previous;
                else
                    tail = current.Previous;

                count--;
                return true;
            }
            current = current.Next;
        }
        return false;
    }

    // 4. Очистка списка
    public void Clear()
    {
        head = null;
        tail = null;
        count = 0;
    }

    // 5. Поиск номера элемента в списке (первое вхождение, возвращает индекс или -1)
    public int IndexOf(T data)
    {
        DoubleNode<T> current = head;
        int index = 0;

        while (current != null)
        {
            if (current.Data.Equals(data))
                return index;
            current = current.Next;
            index++;
        }
        return -1;
    }

    // Просмотр списка 
    public T[] ToArray()
    {
        T[] result = new T[count];
        DoubleNode<T> current = head;
        int i = 0;

        while (current != null)
        {
            result[i++] = current.Data;
            current = current.Next;
        }
        return result;
    }

    // Для использования foreach
    public IEnumerator<T> GetEnumerator()
    {
        DoubleNode<T> current = head;
        while (current != null)
        {
            yield return current.Data;
            current = current.Next;
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}

// Главная программа
class Program
{
    static void Main()
    {
        // Создаём двунаправленный список с числовым информационным полем
        DoublyLinkedList<int> numbers = new DoublyLinkedList<int>();

        Console.WriteLine("Введите числа (для завершения введите '.'):");
        Console.WriteLine("Если будет введено трёхзначное число, то оно отменит предыдущее число.\n");

        int? lastValidNumber = null;

        while (true)
        {
            Console.Write("Введите число: ");
            string input = Console.ReadLine();

            // Проверка на завершение ввода
            if (input == ".")
                break;

            // Попытка преобразовать ввод в число
            if (!int.TryParse(input, out int currentNumber))
            {
                Console.WriteLine("Ошибка: введите корректное число или '.' для завершения.");
                continue;
            }

            // Проверка, является ли число трёхзначным
            bool isThreeDigit = Math.Abs(currentNumber) >= 100 && Math.Abs(currentNumber) <= 999;

            if (isThreeDigit)
            {
                // Трёхзначное число — отмена предыдущего числа
                if (lastValidNumber.HasValue)
                {
                    Console.WriteLine($"Число {currentNumber} является трёхзначным. Удаляем предыдущее число {lastValidNumber.Value}.");
                    numbers.Remove(lastValidNumber.Value);
                    lastValidNumber = null;
                }
                else
                {
                    Console.WriteLine($"Число {currentNumber} является трёхзначным, но предыдущего числа нет. Ничего не удаляем.");
                }
                // Трёхзначное число в список не добавляем
            }
            else
            {
                // Обычное число — добавляем в конец списка
                numbers.Add(currentNumber);
                lastValidNumber = currentNumber;
                Console.WriteLine($"Число {currentNumber} добавлено в список.");
            }

            // Вывод текущего состояния списка
            Console.Write("Текущий список: ");
            var arr = numbers.ToArray();
            if (arr.Length == 0)
                Console.WriteLine("(пусто)");
            else
                Console.WriteLine(string.Join(" , ", arr));
            Console.WriteLine();
        }

        // Финальный вывод результата
        Console.WriteLine("\nРезультат: ");
        Console.WriteLine($"Всего чисел в списке: {numbers.Count}");
        Console.Write("Итоговая последовательность: ");
        var finalArray = numbers.ToArray();
        if (finalArray.Length == 0)
            Console.WriteLine("(пусто)");
        else
            Console.WriteLine(string.Join(" , ", finalArray));

        // Демонстрация всех методов через меню (для проверки работоспособности)
        ShowMenu(numbers);
    }

    static void ShowMenu(DoublyLinkedList<int> list)
    {
        while (true)
        {
            Console.WriteLine("\nМЕНЮ");
            Console.WriteLine("1. Добавить элемент в конец");
            Console.WriteLine("2. Добавить элемент в начало");
            Console.WriteLine("3. Удалить элемент по значению");
            Console.WriteLine("4. Очистить список");
            Console.WriteLine("5. Найти номер элемента по значению");
            Console.WriteLine("6. Просмотреть список");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите действие: ");

            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    Console.Write("Введите число для добавления в конец: ");
                    if (int.TryParse(Console.ReadLine(), out int addEnd))
                    {
                        list.Add(addEnd);
                        Console.WriteLine($"Число {addEnd} добавлено в конец.");
                    }
                    else
                        Console.WriteLine("Ошибка ввода.");
                    break;

                case "2":
                    Console.Write("Введите число для добавления в начало: ");
                    if (int.TryParse(Console.ReadLine(), out int addStart))
                    {
                        list.AddFirst(addStart);
                        Console.WriteLine($"Число {addStart} добавлено в начало.");
                    }
                    else
                        Console.WriteLine("Ошибка ввода.");
                    break;

                case "3":
                    Console.Write("Введите число для удаления: ");
                    if (int.TryParse(Console.ReadLine(), out int removeVal))
                    {
                        if (list.Remove(removeVal))
                            Console.WriteLine($"Число {removeVal} удалено.");
                        else
                            Console.WriteLine($"Число {removeVal} не найдено.");
                    }
                    else
                        Console.WriteLine("Ошибка ввода.");
                    break;

                case "4":
                    if (list.Count == 0)
                    {
                        Console.WriteLine("Список уже очищен!!!!");
                    }
                    else
                    {
                        list.Clear();
                        Console.WriteLine("Список очищен.");
                    }
                    
                    break;

                case "5":
                    Console.Write("Введите число для поиска: ");
                    if (int.TryParse(Console.ReadLine(), out int searchVal))
                    {
                        int index = list.IndexOf(searchVal);
                        if (index != -1)
                            Console.WriteLine($"Число {searchVal} найдено на позиции {index}.");
                        else
                            Console.WriteLine($"Число {searchVal} не найдено.");
                    }
                    else
                        Console.WriteLine("Ошибка ввода.");
                    break;

                case "6":
                    Console.Write("Текущий список: ");
                    var arr = list.ToArray();
                    if (arr.Length == 0)
                        Console.WriteLine("(пусто)");
                    else
                        Console.WriteLine(string.Join(" , ", arr));
                    break;

                case "0":
                    Console.WriteLine("ВЫХОД");
                    return;

                default:
                    Console.WriteLine("Неверный пункт меню.");
                    break;
            }
        }
    }
}