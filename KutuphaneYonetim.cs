#nullable disable
using System;  
using System.Collections.Generic;

namespace KutuphaneSistemi
{
    // Kitap Düğümü
    public class KitapNode
    {
        public Kitap Data;
        public KitapNode Next;
        public KitapNode(Kitap d)
        {
            Data = d;
            Next = null; 
        }
    }

    // Öğrenci Düğümü
    public class OgrenciNode
    {
        public Ogrenci Data;
        public OgrenciNode Next;
        public OgrenciNode(Ogrenci d)
        {
            Data = d;
            Next = null;
        }
    }

    // İşlem Düğümü
    public class IslemNode
    {
        public Islem Data;
        public IslemNode Next;
        public IslemNode(Islem d)
        {
            Data = d;
            Next = null;
        }
    }
}