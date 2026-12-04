using System.Collections.Generic;

namespace WinFormsApp1
{
    internal class StudentQueue
    {
        public StudentNode front;
        private StudentNode rear;

        public bool IsEmpty()
        {
            return front == null;
        }

        public void Enqueue(Student s)
        {
            StudentNode newNode = new StudentNode();
            newNode.Data = s;

            if (IsEmpty())
            {
                front = newNode;
                rear = newNode;
                return;
            }

            if (s.Priority > front.Data.Priority)
            {
                newNode.Next = front;
                front = newNode;
                return;
            }

            StudentNode current = front;
            while (current.Next != null && current.Next.Data.Priority >= s.Priority)
            {
                current = current.Next;
            }

            newNode.Next = current.Next;
            current.Next = newNode;

            if (newNode.Next == null)
            {
                rear = newNode;
            }
        }

        public Student Dequeue()
        {
            if (IsEmpty())
            {
                return null;
            }

            Student result = front.Data;
            front = front.Next;

            if (front == null)
            {
                rear = null;
            }

            return result;
        }

        public List<Student> ToList()
        {
            List<Student> items = new List<Student>();
            StudentNode current = front;

            while (current != null)
            {
                items.Add(current.Data);
                current = current.Next;
            }

            return items;
        }
    }
}