using System;
using System.Collections.Generic;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Vector
{
    public class SelectionSort : ISorter
    {
        public void Sort<K>(K[] array, int index, int num, IComparer<K> comparer) where K : IComparable<K>
        {
            // Check for invalid input parameters
            if (array == null)
            {
                throw new ArgumentNullException("Array cannot be null.");
            }
            if (index < 0 || num < 0)
            {
                throw new ArgumentOutOfRangeException("Index and num cannot be negative.");
            }
            if (index + num > array.Length)
            {
                throw new ArgumentException("Invalid range specified.");
            }

            // Get the default comparer if none is provided
            if (comparer == null)
            {
                comparer = Comparer<K>.Default;
            }

            // Perform Selection Sort
            for (int i = index; i < index + num - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < index + num; j++)
                {
                    if (comparer.Compare(array[j], array[minIndex]) < 0)
                    {
                        minIndex = j;
                    }
                }
                // Swap the found minimum element with the current element
                K temp = array[minIndex];
                array[minIndex] = array[i];
                array[i] = temp;
            }
        }
    }
}
