using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Intrinsics.X86;

namespace AssignmentAdvanced04
{
    public class Program
    {
        static void Main(string[] args)
        {
            #region 1.Given an array of integers, count the frequency of each element using a hash table.

            //int[] arr = { 10, 20, 10, 30, 20, 10, 40, 30, 30 };
            //Dictionary<int,int> number = new Dictionary<int, int>();

            //foreach (var num in arr)
            //{
            //    if (number.ContainsKey(num))
            //        number[num]++;
            //    else
            //        number[num] = 1;
            //}

            //Console.WriteLine("Element: ");
            //foreach (var item in number)
            //    Console.WriteLine($"{item.Key}=>{item.Value}");

            #endregion

            #region 2.You have a hashtable where its values are integers, find the key associated with the highest value.

            //Dictionary<string, int> associated = new Dictionary<string, int>
            //{
            //    {"ahmed",100},
            //    {"Sherif",90},
            //    {"Ali",80},
            //    {"Ehab",70},
            //    {"Mohamed",60},
            //    {"Omar",50},
            //};

            //string maxKey =string.Empty;
            //int maxValue = int.MinValue;

            //foreach (var values in associated)
            //{
            //    if (values.Value > maxValue)
            //    {
            //        maxKey = values.Key;
            //        maxValue = values.Value;
            //    }
            //}

            //Console.WriteLine($"Key with highest value = {maxKey}, Value = {maxValue}");

            #endregion

            #region 3.You have a hashtable , the  user will enter targetValue find all keys that associated with a specific targetValue
            //Note: if the targetValue not found print(“Key not found”)
            //Ex:
            // Input:
            // { "key1", "apple" }, { "key2", "banana" }, { "key3", "apple" }
            //apple
            //Output:
            //key1
            //key3

            //Dictionary<string, string> keys = new Dictionary<string, string>
            //{
            //    { "key1", "apple" }, { "key2", "banana" }, { "key3", "apple" }
            //};

            //Console.WriteLine("Enter target value: ");
            //string targetValue = Console.ReadLine();
            //bool found = false;

            //foreach (var res in keys)
            //{
            //    if (res.Value == targetValue)
            //    {
            //        found = true;
            //        Console.WriteLine(res.Key);
            //    }
            //}

            //if(!found)
            //    Console.WriteLine("Key not found");

            #endregion

            #region 4.Given an array of strings, group anagrams together.

            //string[] words = { "eat", "tea", "tan", "ate", "nat", "bat" };
            //var anagramGroups =  GroupAnagrams(words);

            //Console.WriteLine("Group Anagrams ");

            //foreach (var group in anagramGroups)
            //    Console.WriteLine($"[{string.Join(", ", group)}]");


            #endregion

            #region 5.Given an array of integers, check if the array contains any duplicates.

            //int[] num1 = { 1, 2, 3, 4, 5 };
            //int[] num2 = { 1, 2, 3, 4, 5 };

            //Console.WriteLine(ContainsDuplicates(num1) ? "Contains duplicates" : "No duplicates");
            //Console.WriteLine(ContainsDuplicates(num2) ? "Contains duplicates" : "No duplicates");

            #endregion


            #region 6.Implement a SortedDictionary that stores student IDs (int) and their names (string). Perform operations like adding, removing, and retrieving student names.

            //SortedDictionary<int,string> student = new SortedDictionary<int, string>();

            //student.Add(100, "ahmed");
            //student.Add(90, "Sherif");
            //student.Add(80, "Ali");
            //student.Add(70, "Ehab");
            //student.Add(60, "Mohamed");
            //student.Add(50, "Omar");

            //Console.WriteLine("== All Students (Sorted by ID) ==");
            //foreach (var stu in student)
            //    Console.WriteLine($"ID: {stu.Key}, Name: {stu.Value}");

            //Console.WriteLine("\nRetrieve student with ID 100:");
            //if(student.TryGetValue(100,out string name))
            //    Console.WriteLine($"Student ID 100 => {name}");
            //else
            //    Console.WriteLine("Student not found");

            //Console.WriteLine("\nRemoving student with ID 50...");
            //student.Remove(50);

            //Console.WriteLine("\n== After Removal ==");

            //foreach (var stud in student)
            //    Console.WriteLine($"ID: {stud.Key}, Name: {stud.Value}");

            #endregion

            #region 7.Create an employee directory where employee IDs(int) are keys and employee names(string) are values. Use a SortedList to manage and retrieve employees in order of their IDs.

            //SortedList<int,string> employee = new SortedList<int, string>();

            //employee.Add(100, "ahmed");
            //employee.Add(90, "Sherif");
            //employee.Add(80, "Ali");
            //employee.Add(70, "Ehab");
            //employee.Add(60, "Mohamed");
            //employee.Add(50, "Omar");

            //Console.WriteLine("== All employees (Sorted by ID) ==");
            //foreach (var emp in employee)
            //    Console.WriteLine($"ID: {emp.Key}, Name: {emp.Value}");

            //Console.WriteLine("\nRetrieve employee with ID: ");
            //int searchId = 100;
            //if (employee.ContainsKey(searchId))
            //      Console.WriteLine($"Employee with ID {searchId}: {employee[searchId]}");
            //else
            //    Console.WriteLine($"Employee with ID {searchId} not found");


            //Console.WriteLine("\nRemoving employee with ID 50...");
            //employee.Remove(50);

            //Console.WriteLine("\n== After Removal ==");

            //foreach (var emps in employee)
            //    Console.WriteLine($"ID: {emps.Key}, Name: {emps.Value}");


            #endregion

            #region 8.Given an array of integers from 1 to N with some numbers missing, find the missing numbers.

            //int N = 10;
            //int[] arrNum = { 1, 2, 4, 6, 7, 9, 10 };

            //var missing = FindMissingNumbers(arrNum, N);

            //Console.WriteLine("Missing numbers: " + string.Join(", ", missing));

            #endregion

            #region 9.You  have a list of integers with possible duplicates, create a HashSet that contains only unique values.

            //List<int> numbers = new List<int> { 1, 2, 3, 2, 4, 5, 1, 6, 3 };
            //HashSet<int> uniqueNumbers = new HashSet<int>(numbers);

            //Console.WriteLine("Unique values:");
            //foreach (var num in uniqueNumbers)
            //    Console.Write(num + " ");


            #endregion

            #region 10.You have a hashtable with unique values, create a new hashtable where the keys and values are swapped.

            //Hashtable original = new Hashtable
            //{
            //    {1, "A"},
            //    {2, "B"},
            //    {3, "C"},
            //    {4, "D"}
            //};

            //Hashtable swapped = new Hashtable();

            //foreach (DictionaryEntry entry in original)
            //    swapped[entry.Value] = entry.Key;


            //Console.WriteLine("Original Hashtable:");
            //foreach (DictionaryEntry entry in original)
            //    Console.WriteLine($"{entry.Key} : {entry.Value}");

            //Console.WriteLine("\nSwapped Hashtable:");
            //foreach (DictionaryEntry entry in swapped)
            //    Console.WriteLine($"{entry.Key} : {entry.Value}");


            #endregion

            #region 11.Find the union of two sets, returning the unique elements from both se

            //HashSet<int> set1 = new HashSet<int> { 1, 2, 3, 4 };
            //HashSet<int> set2 = new HashSet<int> { 3, 4, 5, 6 };

            //set1.UnionWith(set2);
            //Console.WriteLine("Union of sets: " + string.Join(", ", set1));

            #endregion

            #region 12.You have a dictionary with string keys, the user will enter targetChar , count how many keys start with this targetChar.
            //  Ex:
            // Input:
            // {“apple”,1},
            //{“animal”,2},
            //{“airport”,3}
            //  a
            //Output:
            //3

            //Dictionary<string, int> dict = new Dictionary<string, int>
            //{
            //    { "apple", 1 },
            //    { "animal", 2 },
            //    { "airport", 3 },
            //    { "banana", 4 },
            //    { "ball", 5 }
            //};

            //Console.WriteLine("Enter target char:");
            //char targetChar = Console.ReadLine()[0];
            //int count = CountKeysStartingWith(dict, targetChar);
            //Console.WriteLine($"Number of keys starting with '{targetChar}': {count}");


            #endregion

            #region 13.You have a sorted set , the user will enter an integer target, find all elements that are greater than target and add them in the list.

            //SortedSet<int> numbers = new SortedSet<int> { 1, 3, 5, 7, 9, 11, 13 };

            //Console.WriteLine("Enter target number:");
            //int target = int.Parse(Console.ReadLine());

            //List<int> greaterThanTarget = FindGreaterElements(numbers, target);

            //Console.WriteLine("Elements greater than target: " + string.Join(", ", greaterThanTarget));

            #endregion

            #region 14.You have a sorted list with integer values, find all the keys associated with even values.

            //SortedList<int, int> sortedList = new SortedList<int, int>
            //{
            //    { 1, 11 },
            //    { 2, 20 },
            //    { 3, 33 },
            //    { 4, 42 },
            //    { 5, 55 }
            //};

            //List<int> evenKeys = FindKeysWithEvenValues(sortedList);

            //Console.WriteLine("Keys with even values: " + string.Join(", ", evenKeys));

            #endregion



        }


        // #region 4
        public static List<List<string>> GroupAnagrams(string[] strings)
        {
            Dictionary<string,List<string>> map = new Dictionary<string, List<string>>();

            foreach (var words in strings)
            {
                char[] chars = words.ToCharArray();
                Array.Sort(chars);
                string key = new string(chars);

                if(!map.ContainsKey(key))
                    map[key] = new List<string>();

                map[key].Add(words);
            }
            return new List<List<string>>(map.Values);
        }

        //#region 5
        public static bool ContainsDuplicates(int[] numb)
        {
            Dictionary<int, bool> duplicate = new Dictionary<int, bool>();

            foreach (var dup in numb)
            {
                if(duplicate.ContainsKey(dup))
                    return true;

                duplicate[dup] = true;
            }

            return false;
        }


        //region 8
        public static List<int> FindMissingNumbers(int[] arrNum, int N)
        {
            Dictionary<int, bool> present = new Dictionary<int, bool>();
            foreach (var arr in arrNum)
            {
               if(!present.ContainsKey(arr))
                    present[arr] = true;
            }

            List<int> missingNumbers = new List<int>(); 

            for (int i = 1; i <= N; i++)
            {
                if (!present.ContainsKey(i))
                    missingNumbers.Add(i);
            }
            return missingNumbers;

        }

        //region 12
        public static int CountKeysStartingWith(Dictionary<string, int> dict, char targetChar)
        {
            int count = 0;

            foreach (var key in dict.Keys)
            {
                if (!string.IsNullOrEmpty(key) && key[0] == targetChar)
                    count++;
            }

            return count;
        }

        //region 13
        public static List<int> FindGreaterElements(SortedSet<int> set, int target)
        {
            List<int> result = new List<int>();

            foreach (var num in set)
            {
                if (num > target)
                    result.Add(num);
            }

            return result;
        }

        // #region 14
        public static List<int> FindKeysWithEvenValues(SortedList<int, int> sortedList)
        {
            List<int> result = new List<int>();

            foreach (var kvp in sortedList)
            {
                if (kvp.Value % 2 == 0)  
                    result.Add(kvp.Key); 
            }

            return result;
        }


    }
}



