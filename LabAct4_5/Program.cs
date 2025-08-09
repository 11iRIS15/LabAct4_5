using System;
using System.Collections.Generic;

class Activity5
{
    static void Main()
    {
        List<int> grades = new List<int>();
        int[] gradeCount = new int[5]; // A, B, C, D, F

        Console.WriteLine("Enter 7 student grades (0–100):");
        while (grades.Count < 7)
        {
            int grade = int.Parse(Console.ReadLine());
            if (grade >= 0 && grade <= 100)
            {
                grades.Add(grade);

                switch (grade)
                {
                    case int g when g >= 90: gradeCount[0]++; break;
                    case int g when g >= 80: gradeCount[1]++; break;
                    case int g when g >= 70: gradeCount[2]++; break;
                    case int g when g >= 60: gradeCount[3]++; break;
                    default: gradeCount[4]++; break;
                }
            }
            else
                Console.WriteLine("Invalid grade. Try again.");
        }

        Console.WriteLine("\nGrade Summary:");
        Console.WriteLine($"A: {gradeCount[0]}, B: {gradeCount[1]}, C: {gradeCount[2]}, D: {gradeCount[3]}, F: {gradeCount[4]}");
    }
}
