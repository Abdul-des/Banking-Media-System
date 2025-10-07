using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APDPA2
{
    public class MAIterator : Iterator
    {
        private MediaAccount mediaAccount;
        private AlbumNode current;

        public MAIterator(MediaAccount mediaAccount)
        {
            this.mediaAccount = mediaAccount;
            this.current = mediaAccount.peek();
        }

        public AlbumNode getNext()
        {
            AlbumNode oldNode = current;
            current = current.Prev; 
            return oldNode;
        }

        public bool hasMore()
        {
            return current != null;
        }
    }

}
