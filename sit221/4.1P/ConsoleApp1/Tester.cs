using System;
using System.Collections.Generic;

namespace Vector
{

    public class AscendingIntComparer : IComparer<int>
    {
        public int Compare(int A, int B)
        {
            return A - B;
        }
    }

    public class DescendingIntComparer : IComparer<int>
    {
        public int Compare(int A, int B)
        {
            return B - A;
        }
    }

    class Tester
    {
        static void Main(string[] args)
        {
            string result = "";
            int problem_size = 20;
            int[] data = new int[problem_size]; data[0] = 333;
            Random k = new Random(1000);
            for (int i = 1; i < problem_size; i++) data[i] = 100 + k.Next(900);
            Vector<int> vector = null;

            // ------------------ BinarySearch ----------------------------------
            int[] temp = null; int check;

            try
            {
                temp = new int[problem_size];
                data.CopyTo(temp, 0);
                Array.Sort(temp, new AscendingIntComparer());
                Console.WriteLine("\nTest A: Search for key 333 in the array of integer numbers sorted via the AscendingIntComparer: ");
                vector = new Vector<int>(problem_size);
                for (int i = 0; i < problem_size; i++) vector.Add(temp[i]);
                Console.WriteLine("Elements in the Vector: " + vector.ToString());
                check = Array.BinarySearch(temp, 333, new AscendingIntComparer());
                check = check < 0 ? -1 : check;
                if (vector.BinarySearch(333, new AscendingIntComparer()) != check)
                {
                    Console.WriteLine(" :: FAIL");
                    result = result + "-";
                }
                else
                {
                    Console.WriteLine(" :: SUCCESS");
                    result = result + "A";
                }
            }
            catch (Exception exception)
            {
                Console.WriteLine(" :: FAIL");
                Console.WriteLine(exception.ToString());
                result = result + "-";
            }

            try
            {
                temp = new int[problem_size];
                data.CopyTo(temp, 0);
                Array.Sort(temp, new AscendingIntComparer());
                Console.WriteLine("\nTest B: Search for key " + (temp[0] - 1) + " in the array of integer numbers sorted via the AscendingIntComparer: ");
                vector = new Vector<int>(problem_size);
                for (int i = 0; i < problem_size; i++) vector.Add(temp[i]);
                Console.WriteLine("Elements in the Vector: " + vector.ToString());
                check = Array.BinarySearch(temp, temp[0] - 1, new AscendingIntComparer());
                check = check < 0 ? -1 : check;
                if (vector.BinarySearch(temp[0] - 1, new AscendingIntComparer()) != check)
                {
                    Console.WriteLine(" :: FAIL");
                    result = result + "-";
                }
                else
                {
                    Console.WriteLine(" :: SUCCESS");
                    result = result + "B";
                }
            }
            catch (Exception exception)
            {
                Console.WriteLine(" :: FAIL");
                Console.WriteLine(exception.ToString());
                result = result + "-";
            }

            try
            {
                temp = new int[problem_size];
                data.CopyTo(temp, 0);
                Array.Sort(temp, new AscendingIntComparer());
                Console.WriteLine("\nTest C: Search for key " + (temp[problem_size - 1] + 1) + " in the array of integer numbers sorted via the AscendingIntComparer: ");
                vector = new Vector<int>(problem_size);
                for (int i = 0; i < problem_size; i++) vector.Add(temp[i]);
                Console.WriteLine("Elements in the Vector: " + vector.ToString());
                check = Array.BinarySearch(temp, temp[problem_size - 1] + 1, new AscendingIntComparer());
                check = check < 0 ? -1 : check;
                if (vector.BinarySearch(temp[problem_size - 1] + 1, new AscendingIntComparer()) != check)
                {
                    Console.WriteLine(" :: FAIL");
                    result = result + "-";
                }
                else
                {
                    Console.WriteLine(" :: SUCCESS");
                    result = result + "C";
                }
            }
            catch (Exception exception)
            {
                Console.WriteLine(" :: FAIL");
                Console.WriteLine(exception.ToString());
                result = result + "-";
            }

            try
            {
                temp = new int[problem_size];
                data.CopyTo(temp, 0);
                Array.Sort(temp, new DescendingIntComparer());
                Console.WriteLine("\nTest D: Search for key 333 in the array of integer numbers sorted via the DescendingIntComparer: ");
                vector = new Vector<int>(problem_size);
                for (int i = 0; i < problem_size; i++) vector.Add(temp[i]);
                Console.WriteLine("Elements in the Vector: " + vector.ToString());
                check = Array.BinarySearch(temp, 333, new DescendingIntComparer());
                check = check < 0 ? -1 : check;
                if (vector.BinarySearch(333, new DescendingIntComparer()) != check)
                {
                    Console.WriteLine(" :: FAIL");
                    result = result + "-";
                }
                else
                {
                    Console.WriteLine(" :: SUCCESS");
                    result = result + "D";
                }
            }
            catch (Exception exception)
            {
                Console.WriteLine(" :: FAIL");
                Console.WriteLine(exception.ToString());
                result = result + "-";
            }

            try
            {
                temp = new int[problem_size];
                data.CopyTo(temp, 0);
                Array.Sort(temp, new DescendingIntComparer());
                Console.WriteLine("\nTest E: Search for key " + (temp[0] - 1) + " in the array of integer numbers sorted via the DescendingIntComparer: ");
                vector = new Vector<int>(problem_size);
                for (int i = 0; i < problem_size; i++) vector.Add(temp[i]);
                Console.WriteLine("Elements in the Vector: " + vector.ToString());
                check = Array.BinarySearch(temp, temp[0] - 1, new DescendingIntComparer());
                check = check < 0 ? -1 : check;
                if (vector.BinarySearch(temp[0] - 1, new DescendingIntComparer()) != check)
                {
                    Console.WriteLine(" :: FAIL");
                    result = result + "-";
                }
                else
                {
                    Console.WriteLine(" :: SUCCESS");
                    result = result + "E";
                }
            }
            catch (Exception exception)
            {
                Console.WriteLine(" :: FAIL");
                Console.WriteLine(exception.ToString());
                result = result + "-";
            }

            try
            {
                temp = new int[problem_size];
                data.CopyTo(temp, 0);
                Array.Sort(temp, new DescendingIntComparer());
                Console.WriteLine("\nTest F: Search for key " + (temp[problem_size - 1] + 1) + " in the array of integer numbers sorted via the DescendingIntComparer: ");
                vector = new Vector<int>(problem_size);
                for (int i = 0; i < problem_size; i++) vector.Add(temp[i]);
                Console.WriteLine("Elements in the Vector: " + vector.ToString());
                check = Array.BinarySearch(temp, temp[problem_size - 1] + 1, new DescendingIntComparer());
                check = check < 0 ? -1 : check;
                if (vector.BinarySearch(temp[problem_size - 1] + 1, new DescendingIntComparer()) != check)
                {
                    Console.WriteLine(" :: FAIL");
                    result = result + "-";
                }
                else
                {
                    Console.WriteLine(" :: SUCCESS");
                    result = result + "F";
                }
            }
            catch (Exception exception)
            {
                Console.WriteLine(" :: FAIL");
                Console.WriteLine(exception.ToString());
                result = result + "-";
            }

            // ------ Independent cases

            // Test G: Search for the first element in the array sorted in ascending order.
            try
            {
                temp = new int[problem_size]; // Create a temporary array to hold the sorted data.
                data.CopyTo(temp, 0); // Copy the original data to the temporary array.
                Array.Sort(temp, new AscendingIntComparer()); // Sort the temporary array in ascending order.
                Console.WriteLine("\nTest G: Search for key " + temp[0] + " in the array of integer numbers sorted via the AscendingIntComparer (first element): "); // Print the test description.
                vector = new Vector<int>(problem_size); // Create a new Vector object to hold the data.
                for (int i = 0; i < problem_size; i++) vector.Add(temp[i]); // Add the sorted data to the Vector.
                Console.WriteLine("Elements in the Vector: " + vector.ToString()); // Print the elements in the Vector.
                check = Array.BinarySearch(temp, temp[0], new AscendingIntComparer()); // Perform a binary search on the temporary array using the built-in Array.BinarySearch method.
                check = check < 0 ? -1 : check; // If the key is not found, set the check value to -1.
                if (vector.BinarySearch(temp[0], new AscendingIntComparer()) != check) // Compare the result of the BinarySearch method in the Vector class with the expected result.
                {
                    Console.WriteLine(" :: FAIL"); // If the results do not match, print "FAIL".
                    result = result + "-"; // Append "-" to the result string.
                }
                else
                {
                    Console.WriteLine(" :: SUCCESS"); // If the results match, print "SUCCESS".
                    result = result + "G"; // Append "G" to the result string.
                }
            }
            catch (Exception exception)
            {
                Console.WriteLine(" :: FAIL"); // If an exception is caught, print "FAIL".
                Console.WriteLine(exception.ToString()); // Print the exception message.
                result = result + "-"; // Append "-" to the result string.
            }

            // Test H: Search for the last element in the array sorted in ascending order.
            try
            {
                temp = new int[problem_size];
                data.CopyTo(temp, 0);
                Array.Sort(temp, new AscendingIntComparer());
                Console.WriteLine("\nTest H: Search for key " + temp[problem_size - 1] + " in the array of integer numbers sorted via the AscendingIntComparer (last element): ");
                vector = new Vector<int>(problem_size);
                for (int i = 0; i < problem_size; i++) vector.Add(temp[i]);
                Console.WriteLine("Elements in the Vector: " + vector.ToString());
                check = Array.BinarySearch(temp, temp[problem_size - 1], new AscendingIntComparer());
                check = check < 0 ? -1 : check;
                if (vector.BinarySearch(temp[problem_size - 1], new AscendingIntComparer()) != check)
                {
                    Console.WriteLine(" :: FAIL");
                    result = result + "-";
                }
                else
                {
                    Console.WriteLine(" :: SUCCESS");
                    result = result + "H";
                }
            }
            catch (Exception exception)
            {
                Console.WriteLine(" :: FAIL");
                Console.WriteLine(exception.ToString());
                result = result + "-";
            }

            // Test I: Search for the middle element in the array sorted in ascending order.
            try
            {
                temp = new int[problem_size];
                data.CopyTo(temp, 0);
                Array.Sort(temp, new AscendingIntComparer());
                Console.WriteLine("\nTest I: Search for key " + temp[problem_size / 2] + " in the array of integer numbers sorted via the AscendingIntComparer (middle element): ");
                vector = new Vector<int>(problem_size);
                for (int i = 0; i < problem_size; i++) vector.Add(temp[i]);
                Console.WriteLine("Elements in the Vector: " + vector.ToString());
                check = Array.BinarySearch(temp, temp[problem_size / 2], new AscendingIntComparer());
                check = check < 0 ? -1 : check;
                if (vector.BinarySearch(temp[problem_size / 2], new AscendingIntComparer()) != check)
                {
                    Console.WriteLine(" :: FAIL");
                    result = result + "-";
                }
                else
                {
                    Console.WriteLine(" :: SUCCESS");
                    result = result + "I";
                }
            }
            catch (Exception exception)
            {
                Console.WriteLine(" :: FAIL");
                Console.WriteLine(exception.ToString());
                result = result + "-";
            }

            // Test J: Search for the first element in the array sorted in descending order.
            try
            {
                temp = new int[problem_size];
                data.CopyTo(temp, 0);
                Array.Sort(temp, new DescendingIntComparer());
                Console.WriteLine("\nTest J: Search for key " + temp[0] + " in the array of integer numbers sorted via the DescendingIntComparer (first element): ");
                vector = new Vector<int>(problem_size);
                for (int i = 0; i < problem_size; i++) vector.Add(temp[i]);
                Console.WriteLine("Elements in the Vector: " + vector.ToString());
                check = Array.BinarySearch(temp, temp[0], new DescendingIntComparer());
                check = check < 0 ? -1 : check;
                if (vector.BinarySearch(temp[0], new DescendingIntComparer()) != check)
                {
                    Console.WriteLine(" :: FAIL");
                    result = result + "-";
                }
                else
                {
                    Console.WriteLine(" :: SUCCESS");
                    result = result + "J";
                }
            }
            catch (Exception exception)
            {
                Console.WriteLine(" :: FAIL");
                Console.WriteLine(exception.ToString());
                result = result + "-";
            }

            // Test K: Search for the last element in the array sorted in descending order.
            try
            {
                temp = new int[problem_size];
                data.CopyTo(temp, 0);
                Array.Sort(temp, new DescendingIntComparer());
                Console.WriteLine("\nTest K: Search for key " + temp[problem_size - 1] + " in the array of integer numbers sorted via the DescendingIntComparer (last element): ");
                vector = new Vector<int>(problem_size);
                for (int i = 0; i < problem_size; i++) vector.Add(temp[i]);
                Console.WriteLine("Elements in the Vector: " + vector.ToString());
                check = Array.BinarySearch(temp, temp[problem_size - 1], new DescendingIntComparer());
                check = check < 0 ? -1 : check;
                if (vector.BinarySearch(temp[problem_size - 1], new DescendingIntComparer()) != check)
                {
                    Console.WriteLine(" :: FAIL");
                    result = result + "-";
                }
                else
                {
                    Console.WriteLine(" :: SUCCESS");
                    result = result + "K";
                }
            }
            catch (Exception exception)
            {
                Console.WriteLine(" :: FAIL");
                Console.WriteLine(exception.ToString());
                result = result + "-";
            }

            // Test L: Search for the middle element in the array sorted in descending order.
            try
            {
                temp = new int[problem_size];
                data.CopyTo(temp, 0);
                Array.Sort(temp, new DescendingIntComparer());
                Console.WriteLine("\nTest L: Search for key " + temp[problem_size / 2] + " in the array of integer numbers sorted via the DescendingIntComparer (middle element): ");
                vector = new Vector<int>(problem_size);
                for (int i = 0; i < problem_size; i++) vector.Add(temp[i]);
                Console.WriteLine("Elements in the Vector: " + vector.ToString());
                check = Array.BinarySearch(temp, temp[problem_size / 2], new DescendingIntComparer());
                check = check < 0 ? -1 : check;
                if (vector.BinarySearch(temp[problem_size / 2], new DescendingIntComparer()) != check)
                {
                    Console.WriteLine(" :: FAIL");
                    result = result + "-";
                }
                else
                {
                    Console.WriteLine(" :: SUCCESS");
                    result = result + "L";
                }
            }
            catch (Exception exception)
            {
                Console.WriteLine(" :: FAIL");
                Console.WriteLine(exception.ToString());
                result = result + "-";
            }

            Console.WriteLine("\n\n ------------------- SUMMARY ------------------- ");
            Console.WriteLine("Tests passed: " + result);
            Console.ReadKey();
        }
    }
}
