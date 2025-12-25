namespace KutuphaneSistemi
{
    
    public class QueueNode
    {
        public Ogrenci Data { get; set; }
        public QueueNode Next { get; set; }
        public QueueNode(Ogrenci data) { Data = data; Next = null; }
    }

    public class RezervasyonQueue
    {
        private QueueNode front;
        private QueueNode rear;
        public int Count { get; private set; } = 0;


        public void Enqueue(Ogrenci student) // Kuyruğa ekle
        {
            QueueNode newNode = new QueueNode(student);
            if (IsEmpty()) { front = newNode; rear = newNode; }
            else { rear.Next = newNode; rear = newNode; }
            Count++;
        }

        
        public Ogrenci Dequeue() // Kuyruktan çıkar
        {
            if (IsEmpty()) return null;
            Ogrenci data = front.Data;
            front = front.Next;
            if (front == null) rear = null;
            Count--;
            return data;
        }

        public bool IsEmpty() => Count == 0;
    }
}