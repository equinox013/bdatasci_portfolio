using System;
using System.Collections.Generic;
using System.Text;

namespace Vector
{
    public class Vector<T> where T : IComparable<T>
    {
        // This constant determines the default number of elements in a newly created vector.
        // It is also used to extended the capacity of the existing vector
        private const int DEFAULT_CAPACITY = 10;

        // This array represents the internal data structure wrapped by the vector class.
        // In fact, all the elements are to be stored in this private  array. 
        // You will just write extra functionality (methods) to make the work with the array more convenient for the user.
        private T[] data;

        // This property represents the number of elements in the vector
        public int Count { get; private set; } = 0;

        // This property represents the maximum number of elements (capacity) in the vector
        public int Capacity
        {
            get { return data.Length; }
        }

        // This is an overloaded constructor
        public Vector(int capacity)
        {
            data = new T[capacity];
        }

        // This is the implementation of the default constructor
        public Vector() : this(DEFAULT_CAPACITY) { }

        // An Indexer is a special type of property that allows a class or structure to be accessed the same way as array for its internal collection. 
        // For example, introducing the following indexer you may address an element of the vector as vector[i] or vector[0] or ...
        public T this[int index]
        {
            get
            {
                if (index >= Count || index < 0) throw new IndexOutOfRangeException();
                return data[index];
            }
            set
            {
                if (index >= Count || index < 0) throw new IndexOutOfRangeException();
                data[index] = value;
            }
        }

        // This private method allows extension of the existing capacity of the vector by another 'extraCapacity' elements.
        // The new capacity is equal to the existing one plus 'extraCapacity'.
        // It copies the elements of 'data' (the existing array) to 'newData' (the new array), and then makes data pointing to 'newData'.
        private void ExtendData(int extraCapacity)
        {
            T[] newData = new T[Capacity + extraCapacity];
            for (int i = 0; i < Count; i++) newData[i] = data[i];
            data = newData;
        }

        // This method adds a new element to the existing array.
        // If the internal array is out of capacity, its capacity is first extended to fit the new element.
        public void Add(T element)
        {
            if (Count == Capacity) ExtendData(DEFAULT_CAPACITY);
            data[Count] = element;
            Count++;
        }

        // This method searches for the specified object and returns the zero‐based index of the first occurrence within the entire data structure.
        // This method performs a linear search; therefore, this method is an O(n) runtime complexity operation.
        // If occurrence is not found, then the method returns –1.
        // Note that Equals is the proper method to compare two objects for equality, you must not use operator '=' for this purpose.
        public int IndexOf(T element)
        {
            for (var i = 0; i < Count; i++)
            {
                if (data[i].Equals(element)) return i;
            }
            return -1;
        }

        public void Insert(int index, T element)
        {
            // Check if the index is valid.
            if (index < 0 || index > Count)
            {
                // If the index is invalid, throw an IndexOutOfRangeException.
                throw new IndexOutOfRangeException("Index out of range.");
            }

            // Check if the array needs to be extended.
            if (Count == Capacity)
            {
                // If the array is full, extend it by the default capacity.
                ExtendData(DEFAULT_CAPACITY);
            }

            // Shift the elements to the right to make space for the new element.
            for (int i = Count; i > index; i--)
            {
                // Move each element one position to the right, starting from the end of the array.
                data[i] = data[i - 1];
            }

            // Insert the new element.
            data[index] = element;

            // Increment the count of elements in the vector.
            Count++;
        }

        public void Clear()
        {
            // Set each element in the array to its default value.
            for (int i = 0; i < Count; i++)
            {
                data[i] = default(T);
            }

            // Reset the count to zero to effectively remove all elements.
            Count = 0;
        }

        public bool Contains(T element)
        {
            // Use the IndexOf method to check if the element exists in the array.
            // If the element is found, IndexOf returns its index, which is not -1.
            return IndexOf(element) != -1;
        }

        public bool Remove(T element)
        {
            // Find the index of the element to remove using the IndexOf method.
            int index = IndexOf(element);

            // If the element is found, remove it using the RemoveAt method.
            if (index != -1)
            {
                RemoveAt(index);
                return true;
            }

            // Otherwise, return false.
            return false;
        }

        public void RemoveAt(int index)
        {
            // Check if the index is valid.
            if (index < 0 || index >= Count)
            {
                // If the index is invalid, throw an IndexOutOfRangeException.
                throw new IndexOutOfRangeException("Index out of range.");
            }

            // Shift the elements to the left to close the gap left by the removed element.
            for (int i = index; i < Count - 1; i++)
            {
                // Move each element one position to the left, starting from the removed element.
                data[i] = data[i + 1];
            }

            // Decrement the count of elements in the vector.
            Count--;
        }

        public override string ToString()
        {
            // Create a new StringBuilder object to store the string representation of the vector.
            StringBuilder sb = new StringBuilder();

            // Append the opening bracket to the string.
            sb.Append("[");

            // Iterate over the elements of the vector and append each element to the string, followed by a comma.
            for (int i = 0; i < Count; i++)
            {
                // Append the current element to the string.
                sb.Append(data[i]);

                // If this is not the last element, append a comma.
                if (i < Count - 1)
                {
                    sb.Append(",");
                }
            }

            // Append the closing bracket to the string.
            sb.Append("]");

            // Return the string representation of the vector.
            return sb.ToString();
        }

        // This method sorts the elements in the `data` array using the default comparer for the type T.
        public void Sort()
        {
            Array.Sort(data, 0, Count); // Sorts the elements in the `data` array starting from index 0 and covering 'Count' number of elements.
        }

        // This method sorts the elements in the `data` array using a custom comparer provided as an argument.
        public void Sort(IComparer<T> comparer)
        {
            Array.Sort(data, 0, Count, comparer); // Sorts the elements in the `data` array using the provided `comparer` object.
        }

        public void Sort(ISorter algorithm, IComparer<T> comparer)
        {
            if (algorithm == null)
            {
                // Default sorting using Array.Sort with the provided comparer or the default comparer for type T.
                if (comparer == null)
                {
                    Array.Sort(data, 0, Count); // Use the default comparer for type T.
                }
                else
                {
                    Array.Sort(data, 0, Count, comparer); // Use the provided comparer.
                }
            }
            else
            {
                // Sorting using the provided ISorter implementation.
                algorithm.Sort(data, 0, Count, comparer);
            }
        }

        public int BinarySearch(T item, IComparer<T> comparer = null)
        {
            // Use the default comparer if none is provided.
            if (comparer == null)
            {
                comparer = Comparer<T>.Default;
            }

            // Initialize the left and right pointers.
            int left = 0;
            int right = Count - 1;

            // Perform the binary search.
            while (left <= right)
            {
                // Calculate the middle index.
                int mid = left + (right - left) / 2;

                // Compare the middle element with the item.
                int comparison = comparer.Compare(data[mid], item);

                // If the item is found, return its index.
                if (comparison == 0)
                {
                    return mid;
                }
                // If the item is less than the middle element, search in the left half.
                else if (comparison > 0)
                {
                    right = mid - 1;
                }
                // If the item is greater than the middle element, search in the right half.
                else
                {
                    left = mid + 1;
                }
            }

            // If the item is not found, return -1.
            return -1;
        }
    }
}
