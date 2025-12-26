using System;

namespace KutuphaneSistemi
{
    public class QueueNode
    {
        public Ogrenci Data { get; set; }
        public QueueNode Next { get; set; }

        public QueueNode(Ogrenci data)
        {
            Data = data;
            Next = null;
        }

    }
}
