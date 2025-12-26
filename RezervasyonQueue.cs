#nullable disable
namespace KutuphaneSistemi
{
    
    

    public class RezervasyonQueue
    {
        private QueueNode front;
        private QueueNode rear;
        public int Count { get; private set; } = 0;


        public void Enqueue(Ogrenci Ogrenci) // Kuyruğa ekle
        {
            QueueNode newNode = new QueueNode(Ogrenci);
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