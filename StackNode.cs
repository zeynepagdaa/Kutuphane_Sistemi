using System;

namespace KutuphaneSistemi
{
    public class StackNode
{
    public string Data { get; set; }
    public StackNode? Next { get; set; }

    public StackNode(string data)
    {
        Data = data;
        Next = null;
    }
}
}
