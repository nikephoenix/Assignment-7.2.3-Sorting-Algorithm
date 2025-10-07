// See https://aka.ms/new-console-template for more information

/*Given two strings s and t, return true if t is an anagram of s, and false otherwise.

An Anagram is a word or phrase formed by rearranging the letters of a different word or phrase, typically using all the original letters exactly once.

Example 1:

Input: s = "anagram", t = "nagaram"

Output: true

Example 2:

Input: s = "rat", t = "car"

Output: false 

Solve using a Selection Sort*/

using System;

public class AnagramChecker
{
    public static void Main()
    {
        Console.Write("Enter first string: ");
        string s = Console.ReadLine();

        Console.Write("Enter second string: ");
        string t = Console.ReadLine();

        bool result = IsAnagram(s, t);
        Console.WriteLine("Are the two strings anagrams? " + result);
    }

    public static bool IsAnagram(string s, string t)
    {
        // If lengths differ, not an anagram
        if (s.Length != t.Length)
            return false;

        // Convert strings to character arrays
        char[] arrS = s.ToLower().ToCharArray();
        char[] arrT = t.ToLower().ToCharArray();

        // Sort both using selection sort
        SelectionSort(arrS);
        SelectionSort(arrT);

        // Compare sorted arrays
        for (int i = 0; i < arrS.Length; i++)
        {
            if (arrS[i] != arrT[i])
                return false;
        }

        return true;
    }

    public static void SelectionSort(char[] arr)
    {
        int n = arr.Length;

        for (int i = 0; i < n - 1; i++)
        {
            int minIndex = i;

            // Find index of smallest element in the remaining unsorted part
            for (int j = i + 1; j < n; j++)
            {
                if (arr[j] < arr[minIndex])
                    minIndex = j;
            }

            // Swap if smaller element found
            if (minIndex != i)
            {
                char temp = arr[i];
                arr[i] = arr[minIndex];
                arr[minIndex] = temp;
            }
        }
    }
}





