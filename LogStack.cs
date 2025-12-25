namespace KutuphaneSistemi
{

    public class StackNode
    {
        public string Data { get; set; }
        public StackNode Next { get; set; }
        public StackNode(string data) { Data = data; Next = null; }
    }

    public class LogStack
    {
        private StackNode top;
        public int Count { get; private set; } = 0;


        public void Push(string LogMessage) // Yığına ekleme 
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