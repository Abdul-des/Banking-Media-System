using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;
using System.Xml.Linq;

namespace APDPA2
{
    public class AlbumNode
    {
        public string Name, Artist;
        public double Price;
        public AlbumNode Next, Prev;
        

        public AlbumNode(string name, string artist, double price)
        {
            Name = name;
            Artist = artist;
            Price = price;
        }

        public String name
        {
            get
            {
                return Name;
            }
            set
            {
                Name = value;
            }
        }

        public AlbumNode next
        {
            get
            {
                return Next;
            }
            set
            {
                Next = value;
            }
        }

        public AlbumNode prev
        {
            get
            {
                return Prev;
            }
            set
            {
                Prev = value;
            }
        }

        public string details()
        {
            return Name+"by"+Artist+"priced"+Price;
        }

        
    }


}

