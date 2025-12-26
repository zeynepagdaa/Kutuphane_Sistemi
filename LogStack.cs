#nullable disable
using System;
using System.Collections.Generic;
namespace KutuphaneSistemi
{



    public class LogStack
    {
        private StackNode top = null!;
        public int Count { get; private set; } = 0;

        public void Push(string LogMessage)
        {
            StackNode newNode = new StackNode(LogMessage);
            newNode.Next = top;
            top = newNode;
            Count++;
        }


        public string Pop() // Yığından çıkarma 
        {
            if (IsEmpty()) return null;
            string data = top.Data;
            top = top.Next;
            Count--;
            return data;
        }

        public bool IsEmpty() => Count == 0;

        
        public System.Collections.Generic.List<string> GetAllLogs()
        {
            var logs = new System.Collections.Generic.List<string>();
            StackNode current = top;
            while (current != null) { logs.Add(current.Data); current = current.Next; }
            return logs;
        }
    }
}