using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APDPA2
{
    public interface IterableCollection
    {
        bool addAlbum(Album album);
        Iterator createIterator();
    }
}
