using System;
using System.Collections.Generic;
public class Program
{
    public static void Main(string[] args)
    {
        HashSet<string> set = new HashSet<string>();

        string[] items = { "apple", "banana", "cherry","apple" };

        foreach (var item in items)
        {
            if (!set.Add(item))
            {
                Console.WriteLine($"Item '{item}' already exists in the set.");
            }
        }
        Console.ReadKey();


    }
}