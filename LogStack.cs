#nullable disable
using System;
using System.Collections.Generic;
namespace KutuphaneSistemi
{



    public class LogStack
    {
        private StackNode top = null!;
        public int Count { get; private set; } = 0;

        public void Push(string LogMessage)  //Yığına ekleme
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
        
        public string[] GetAllLogs()
        {
            // Eğer hiç log yoksa boş dizi dön
            if (Count == 0) return new string[0];

            // Log sayısı kadar büyüklükte bir dizi oluştur
            string[] logs = new string[Count];

            StackNode current = top;
            int index = 0;

            // Bağlı listeyi gezip diziye aktar
            while (current != null)
            {
                logs[index] = current.Data;
                current = current.Next;
                index++;
            }
            return logs;
        }
        public bool IsEmpty() => Count == 0;

        
        
    }
}