using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public class Program
    {
        // Linked list node 
        class Node
        {
            public int data;
            public Node next;
        }
        static Node head = null;

        // Function that returns the largest element from the linked list. 
        static int largestElement(Node head)
        {
            // Declare a max variable and initialize it with INT_MIN value.
            // INT_MIN is integer type and its value is -32767 or less. 
            int max = int.MinValue;

            // Check loop while head not equal to NULL 
            while (head != null)
            {
                // If max is less then head->data then 
                // assign value of head->data to max 
                // otherwise node point to next node. 
                if (max < head.data)
                    max = head.data;
                head = head.next;
            }
            return max;
        }

        // Function that returns smallest element from the linked list. 
        static int smallestElement(Node head)
        {
            // Declare a min variable and initialize it with INT_MAX value. 
            // INT_MAX is integer type and its value is 32767 or greater. 
            int min = int.MaxValue;

            // Check loop while head not equal to NULL 
            while (head != null)
            {
                // If min is greater then head->data then 
                // assign value of head->data to min 
                // otherwise node point to next node. 
                if (min > head.data)
                    min = head.data;
                head = head.next;
            }
            return min;
        }

        // Function that push the element in linked list. 
        static void push(int data)
        {
            // Allocate dynamic memory for newNode. 
            Node newNode = new Node();

            // Assign the data into newNode. 
            newNode.data = data;

            // newNode->next assign the address of 
            // head node. 
            newNode.next = (head);

            // newNode become the headNode. 
            (head) = newNode;
        }

        // Display linked list. 
        static void printList(Node head)
        {
            while (head != null)
            {
                Console.Write(head.data + " -> ");
                head = head.next;
            }
            Console.WriteLine("NULL");
        }

        static void Main(string[] args)
        {  
            push(15);
            push(14);
            push(13);
            push(22);
            push(17);

            Console.WriteLine("Linked list is : ");
            printList(head);                            // 17->22->13->14->15->Null

            Console.Write("Maximum element in linked list: "); 
            Console.WriteLine(largestElement(head));          // 22

            Console.Write("Minimum element in linked list: ");
            Console.Write(smallestElement(head));              // 13

            Console.ReadKey();
        }    
    }
}
