using System;
using System.Collections;
using System.Collections.Generic;

public class MyList<T> : IEnumerable<T>
{
    private T[] items;
    private int count;
    private int capacity;

    
    public MyList()//constructors
    {
        capacity = 4;
        items = new T[capacity];
        count = 0;
    }

    public MyList(int initialCapacity)
    {
        if (initialCapacity < 0)
            throw new ArgumentException("Емкость не может быть отрицательной");

        capacity = initialCapacity > 0 ? initialCapacity : 4;
        items = new T[capacity];
        count = 0;
    }

    
    public void Add(T item)//method of adding an element
    {
        if (count == capacity)
        {
            IncreaseCapacity();
        }
        items[count] = item;
        count++;
    }

    private void IncreaseCapacity()//increasing the capacity of the array
    {
        capacity = capacity == 0 ? 4 : capacity * 2;
        T[] newItems = new T[capacity];

        for (int i = 0; i < count; i++)
        {
            newItems[i] = items[i];
        }

        items = newItems;
    }

    
    public T this[int index]//indexer for getting and setting the value of an element
    {
        get
        {
            if (index < 0 || index >= count)
                throw new IndexOutOfRangeException($"Индекс {index} вне границ списка [0, {count - 1}]");
            return items[index];
        }
        set
        {
            if (index < 0 || index >= count)
                throw new IndexOutOfRangeException($"Индекс {index} вне границ списка [0, {count - 1}]");
            items[index] = value;
        }
    }

    public int Count//property for getting the total number of items
    {
        get { return count; }
    }
    public int Capacity//property for obtaining capacity
    {
        get { return capacity; }
    }
    public void RemoveAt(int index)//method for deleting an element by index
    {
        if (index < 0 || index >= count)
            throw new IndexOutOfRangeException($"Индекс {index} вне границ списка [0, {count - 1}]");

        for (int i = index; i < count - 1; i++)
        {
            items[i] = items[i + 1];
        }

        items[count - 1] = default(T);
        count--;
    }
    public void Clear()//method for clearing the list
    {
        for (int i = 0; i < count; i++)
        {
            items[i] = default(T);
        }
        count = 0;
    }
    public IEnumerator<T> GetEnumerator()//implementation of IEnumerable<T> to support collection initializer
    {
        for (int i = 0; i < count; i++)
        {
            yield return items[i];
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}


class Program//main
{
    static void Main(string[] args)
    {
        try
        {
           

          
            MyList<int> numbers = new MyList<int> { 1, 2, 3, 4, 5 };//Creating a list with a collection initializer

            Console.WriteLine($"Количество элементов: {numbers.Count}");
            Console.WriteLine($"Емкость: {numbers.Capacity}");

            Console.WriteLine("Элементы списка:");//output of elements
            for (int i = 0; i < numbers.Count; i++)
            {
                Console.WriteLine($"numbers[{i}] = {numbers[i]}");
            }

            numbers.Add(6);//adding new elements
            numbers.Add(7);
            numbers.Add(8);

            Console.WriteLine($"\nПосле добавления элементов:");
            Console.WriteLine($"Количество элементов: {numbers.Count}");
            Console.WriteLine($"Емкость: {numbers.Capacity}");

            
            numbers[0] = 100;//Using the indexer to change the value
            Console.WriteLine($"\nПосле изменения numbers[0] = 100:");
            Console.WriteLine($"numbers[0] = {numbers[0]}");

            
            numbers.RemoveAt(2);//element deleting
            Console.WriteLine($"\nПосле удаления элемента с индексом 2:");
            Console.WriteLine($"Количество элементов: {numbers.Count}");

           
            Console.WriteLine("\nЭлементы через foreach:");//Output using foreach
            foreach (var number in numbers)
            {
                Console.Write(number + " ");
            }
            Console.WriteLine();

            Console.WriteLine("\n=== Тестирование MyList<string> ===");//Testing myList with strings

            MyList<string> words = new MyList<string> { "Hello", "World" };
            words.Add("C#");
            words.Add("hard");

            Console.WriteLine("Строки в списке:");
            foreach (var word in words)
            {
                Console.WriteLine(word);
            }

            Console.WriteLine($"\nwords[1] = {words[1]}");

           
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }
}