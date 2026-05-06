using System;
using System.Text;

namespace DoublyLinkedList
{
    public class DoublyLinkedList<T>
    {

        // Here is the the nested Node<K> class 
        private class Node<K> : INode<K>
        {
            public K Value { get; set; }
            public Node<K> Next { get; set; }
            public Node<K> Previous { get; set; }

            public Node(K value, Node<K> previous, Node<K> next)
            {
                Value = value;
                Previous = previous;
                Next = next;
            }

            // This is a ToString() method for the Node<K>
            // It represents a node as a tuple {'the previous node's value'-(the node's value)-'the next node's value')}. 
            // 'XXX' is used when the current node matches the First or the Last of the DoublyLinkedList<T>
            public override string ToString()
            {
                StringBuilder s = new StringBuilder();
                s.Append("{");
                s.Append(Previous.Previous == null ? "XXX" : Previous.Value.ToString());
                s.Append("-(");
                s.Append(Value);
                s.Append(")-");
                s.Append(Next.Next == null ? "XXX" : Next.Value.ToString());
                s.Append("}");
                return s.ToString();
            }

        }

        // Here is where the description of the methods and attributes of the DoublyLinkedList<T> class starts

        // An important aspect of the DoublyLinkedList<T> is the use of two auxiliary nodes: the Head and the Tail. 
        // The both are introduced in order to significantly simplify the implementation of the class and make insertion functionality reduced just to a AddBetween(...)
        // These properties are private, thus are invisible to a user of the data structure, but are always maintained in it, even when the DoublyLinkedList<T> is formally empty. 
        // Remember about this crucial fact when you design and code other functions of the DoublyLinkedList<T> in this task.
        private Node<T> Head { get; set; }
        private Node<T> Tail { get; set; }
        public int Count { get; private set; } = 0;

        public DoublyLinkedList()
        {
            Head = new Node<T>(default(T), null, null);
            Tail = new Node<T>(default(T), Head, null);
            Head.Next = Tail;
        }

        public INode<T> First
        {
            get
            {
                if (Count == 0) return null;
                else return Head.Next;
            }
        }

        public INode<T> Last
        {
            get
            {
                if (Count == 0) return null;
                else return Tail.Previous;
            }
        }

        public INode<T> After(INode<T> node)
        {
            if (node == null) throw new NullReferenceException();
            Node<T> node_current = node as Node<T>;
            if (node_current.Previous == null || node_current.Next == null) throw new InvalidOperationException("The node referred as 'before' is no longer in the list");
            if (node_current.Next.Equals(Tail)) return null;
            else return node_current.Next;
        }

        public INode<T> AddLast(T value)
        {
            return AddBetween(value, Tail.Previous, Tail);
        }

        // This is a private method that creates a new node and inserts it in between the two given nodes referred as the previous and the next.
        // Use it when you wish to insert a new value (node) into the DoublyLinkedList<T>
        private Node<T> AddBetween(T value, Node<T> previous, Node<T> next)
        {
            Node<T> node = new Node<T>(value, previous, next);
            previous.Next = node;
            next.Previous = node;
            Count++;
            return node;
        }

        public INode<T> Find(T value)
        {
            Node<T> node = Head.Next;
            while (!node.Equals(Tail))
            {
                if (node.Value.Equals(value)) return node;
                node = node.Next;
            }
            return null;
        }

        public override string ToString()
        {
            if (Count == 0) return "[]";
            StringBuilder s = new StringBuilder();
            s.Append("[");
            int k = 0;
            Node<T> node = Head.Next;
            while (!node.Equals(Tail))
            {
                s.Append(node.ToString());
                node = node.Next;
                if (k < Count - 1) s.Append(",");
                k++;
            }
            s.Append("]");
            return s.ToString();
        }

        public INode<T> Before(INode<T> node)
        {
            // Returns the node cast into the INode<T> that precedes the specified node in the DoublyLinkedList<T>.
            // If the given node is null, the method throws the ArgumentNullException.
            // If the node is not in the current DoublyLinkedList<T>, the method throws the InvalidOperationException.
            if (node == null) throw new ArgumentNullException(nameof(node), "The node cannot be null.");

            Node<T> currentNode = node as Node<T>;

            if (currentNode == Head.Next)
            {
                return null;
            }

            if (currentNode == null || currentNode.Previous == null || currentNode.Next == null)
            {
                throw new InvalidOperationException("The node is not in the list.");
            }

            return currentNode.Previous;
        }

        public INode<T> AddFirst(T value)
        {
            // Adds a new node containing the specified value at the start of the DoublyLinkedList<T> and returns the new node cast into the INode<T>.
            return AddBetween(value, Head, Head.Next);
        }

        public INode<T> AddBefore(INode<T> before, T value)
        {
            // Adds a new node before the specified node of the DoublyLinkedList<T> and records the given value as its payload.
            // It returns the newly created node cast into the INode<T>. If the given node is null, the method throws the ArgumentNullException.
            // If the given node does not exist in the DoublyLinkedList<T>, the method throws the InvalidOperationException.
            if (before == null) throw new ArgumentNullException(nameof(before), "The node cannot be null.");
            Node<T> beforeNode = before as Node<T>;
            if (beforeNode == null || beforeNode.Previous == null || beforeNode.Next == null)
            {
                throw new InvalidOperationException("The node is not in the list.");
            }
            return AddBetween(value, beforeNode.Previous, beforeNode);
        }

        public INode<T> AddAfter(INode<T> after, T value)
        {
            // Adds a new node after the specified node of the DoublyLinkedList<T> and records the given value as its payload.
            // It returns the newly created node cast into the INode<T>. If the node is null, the method throws the ArgumentNullException.
            // If the node does not exist in the DoublyLinkedList<T>, the method throws the InvalidOperationException.
            if (after == null) throw new ArgumentNullException(nameof(after), "The node cannot be null.");
            Node<T> afterNode = after as Node<T>;
            if (afterNode == null || afterNode.Previous == null || afterNode.Next == null)
            {
                throw new InvalidOperationException("The node is not in the list.");
            }
            return AddBetween(value, afterNode, afterNode.Next);
        }

        public void Clear()
        {
            // Removes all nodes from the DoublyLinkedList<T>.
            // Count is set to zero.
            // For each of the nodes, links to the previous and the next nodes must be nullified.
            Node<T> node = Head.Next;
            while (!node.Equals(Tail))
            {
                Node<T> nextNode = node.Next;
                node.Next = null;
                node.Previous = null;
                node = nextNode;
            }
            Head.Next = Tail;
            Tail.Previous = Head;
            Count = 0;
        }

        public void Remove(INode<T> node)
        {
            // Removes the specified node from the DoublyLinkedList<T>. If node is null, the method throws the ArgumentNullException.
            // If the node does not exist in the DoublyLinkedList<T>, the method throws the InvalidOperationException.
            if (node == null) throw new ArgumentNullException(nameof(node), "The node cannot be null.");
            Node<T> nodeToRemove = node as Node<T>;
            if (nodeToRemove == null || nodeToRemove.Previous == null || nodeToRemove.Next == null)
            {
                throw new InvalidOperationException("The node is not in the list.");
            }
            nodeToRemove.Previous.Next = nodeToRemove.Next;
            nodeToRemove.Next.Previous = nodeToRemove.Previous;
            nodeToRemove.Previous = null;
            nodeToRemove.Next = null;
            Count--;
        }

        public void RemoveFirst()
        {
            // Removes the node at the start of the DoublyLinkedList<T>. If the DoublyLinkedList<T> is empty, it throws the InvalidOperationException.
            if (Count == 0) throw new InvalidOperationException("The list is empty.");
            Remove(Head.Next);
        }

        public void RemoveLast()
        {
            // Removes the node at the end of the DoublyLinkedList<T>. If the DoublyLinkedList<T> is empty, it throws the InvalidOperationException.
            if (Count == 0) throw new InvalidOperationException("The list is empty.");
            Remove(Tail.Previous);
        }

    }
}
