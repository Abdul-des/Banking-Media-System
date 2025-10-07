using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APDPA2
{
    public class MediaAccount : IterableCollection
    {
        private AlbumNode start, end;
        private int count;

        public MediaAccount()
        {
            start = null;
            end = null;
            count = 0;
        }

        public AlbumNode peek()
        {
            return start;
        }

        private bool isEmpty()
        {
            return start == null;
        }

        public int getCount()
        {
            return count;
        }

        public bool addAlbum(Album album)
        {
            AlbumNode newNode = new AlbumNode(album.getTitle(), album.getArtist(), album.getPrice());

            if (isEmpty())
            {
                start = newNode;
                end = newNode;
            }
            else
            {
                newNode.Prev = start;
                start.Next = newNode;
                start = newNode;
            }

            count++;
            return true;
        }

        public Iterator createIterator()
        {
            return new MAIterator(this);
        }
        
    }




}


