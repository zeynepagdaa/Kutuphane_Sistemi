using System;

namespace KutuphaneSistemi
{
	public class Program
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
		public class RezervasyonQueue   
		{
			private QueueNode front;
			private QueueNode rear;

			public int Count { get; private set; } = 0;

			public void Enqueue(Student student)  //Kuyruğa ekleme
			{
				QueueNode newNode = new QueueNode(student);

				if (IsEmpty())
				{
					front = newNode;
					rear = newNode;
				}
				else
				{
					rear.Next = newNode;
					rear = newNode;
				}
				Count++;
			}
			public Student Dequeue()  //Kuyruktan çıkarma
			{
				if (IsEmpty())
					return null;
				Student data = front.Data;
				front = front.Next;

				if (front == null)
					rear = null;
				Count--;
				return data;
			}
			public bool IsEmpty()  //Kuyruğun boş olup olmadığını kontrol etme
			{
				return Count == 0;
			}
		}
	}
}