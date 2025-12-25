using System;

namespace KutuphaneSistemi
{
    public class QueueNode
    {
        public Student Data { get; set; }
        public QueueNode Next { get; set; }

        public QueueNode(Student data)
        {
            Data = data;
            Next = null;
        }

    }
}
