using System;
using System.Collections.Generic;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Vector
{
    public class InsertionSort : ISorter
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

            // Perform Insertion Sort
            for (int i = index + 1; i < index + num; i++)
            {
                K key = array[i];
                int j = i - 1;

                while (j >= index && comparer.Compare(array[j], key) > 0)
                {
                    array[j + 1] = array[j];
                    j--;
                }
                array[j + 1] = key;
            }
        }
    }
}
