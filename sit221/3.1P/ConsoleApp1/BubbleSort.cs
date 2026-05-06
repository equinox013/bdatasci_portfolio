using System;
using System.Collections.Generic;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Vector
{
    public class BubbleSort : ISorter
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

            // Perform Bubble Sort
            for (int i = index; i < index + num - 1; i++)
            {
                for (int j = index; j < index + num - i - 1; j++)
                {
                    if (comparer.Compare(array[j], array[j + 1]) > 0)
                    {
                        // Swap adjacent elements if they are in the wrong order
                        K temp = array[j];
                        array[j] = array[j + 1];
                        array[j + 1] = temp;
                    }
                }
            }
        }
    }
}