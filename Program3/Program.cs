using System;
using System.Collections;
using System.Collections.Generic;

public class MyDictionary<TKey, TValue> : IEnumerable<KeyValuePair<TKey, TValue>>
{
    
    private struct Entry//internal structure to store dictionary entries
    {
        public TKey Key;          
        public TValue Value;      
        public bool IsActive;    
    }
    private Entry[] entries;//array to store dictionary entries
    private int count;  

    
    public MyDictionary()//constructor
    {
        entries = new Entry[4];   
        count = 0;                 
    }
    public void Add(TKey key, TValue value)//add a new key-value pair to the dictionary
    {
        
        if (ContainsKey(key))
            throw new ArgumentException("An element with the same key already exists");
        if (count == entries.Length)
        {
            Array.Resize(ref entries, entries.Length * 2);
        }
        entries[count] = new Entry { Key = key, Value = value, IsActive = true };
        count++;
    }
    public bool ContainsKey(TKey key)
    {
        for (int i = 0; i < count; i++)
        {
            if (entries[i].IsActive && EqualityComparer<TKey>.Default.Equals(entries[i].Key, key))
                return true;
        }
        return false;
    }
    public int Count => count;
    public TValue this[TKey key]//indexer
    {
        get
        {
            for (int i = 0; i < count; i++)
            {
                if (entries[i].IsActive && EqualityComparer<TKey>.Default.Equals(entries[i].Key, key))
                    return entries[i].Value;
            }
            throw new KeyNotFoundException("Key not found");
        }
        set
        {
           
            for (int i = 0; i < count; i++)
            {
                if (entries[i].IsActive && EqualityComparer<TKey>.Default.Equals(entries[i].Key, key))
                {
                    entries[i].Value = value;
                    return;
                }
            }
           
            Add(key, value);
        }
    }

    public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator() //enumerator implementation for foreach support
    {
        for (int i = 0; i < count; i++)
        {
            if (entries[i].IsActive)
                yield return new KeyValuePair<TKey, TValue>(entries[i].Key, entries[i].Value);
        }
    }

    
    IEnumerator IEnumerable.GetEnumerator()//Explicit interface implementation for non-generic enumeration
    {
        return GetEnumerator();
    }
}


class Program//main
{
    static void Main()
    {
        
        MyDictionary<string, int> dict = new MyDictionary<string, int>();//creating a new dictionary with string keys and integer values

      
        dict.Add("one", 1);//add elements
        dict.Add("two", 2);
        dict["three"] = 3;


        Console.WriteLine($"Number of elements: {dict.Count}");
        Console.WriteLine("Dictionary elements:");

       
        foreach (var item in dict)//iterating through all key-value pairs and using foreach
        {
            Console.WriteLine($"{item.Key}: {item.Value}");
        }
        Console.WriteLine($"Value for key 'two': {dict["two"]}");
    }
}