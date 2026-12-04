using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp1
{
    internal class StudentStack
    {
        private StudentNode top;

        public bool IsEmpty()
        {
            return top == null;
        }

        public void Push(Student s)
        {
            StudentNode newNode = new StudentNode();
            newNode.Data = s;
            newNode.Next = top;
            top = newNode;
        }

        public Student Pop()
        {
            if (IsEmpty())
            {
                return null;
            }
            Student result = top.Data;
            top = top.Next;
            return result;
        }


    }
}
