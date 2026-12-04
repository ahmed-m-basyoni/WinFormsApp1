using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp1
{
    internal class StudentLinkedList
    {
        public StudentNode Head;

        public void Add(Student s)
        {
            StudentNode newNode = new StudentNode();
            newNode.Data = s;
            if (Head == null)
            {
                Head = newNode;
            }
            else
            {
                StudentNode current = Head;
                while (current.Next != null)
                {
                    current = current.Next;
                }
                current.Next = newNode;
            }
        }

        public Student Search(int id)
        {
            StudentNode current = Head;
            while (current != null)
            {
                if (current.Data.Id == id)
                {
                    return current.Data;
                }
                current = current.Next;
            }
            return null;
        }
    }
}
