using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APDPA2
{
    public class Album
    {
        private int albumId, year;
        private string artist;
        private string title;
        private double price;

        public Album Prev { get; internal set; }

        public Album()
        {

        }

        public Album(int id,  string title, string artist, int year, double price)
        {
            this.albumId = id;
            this.title = title;
            this.artist = artist;
            this.year = year;
            this.price = price;
        }

        public void setAlbumID(int albumID)
        {
            this.albumId = albumID;
        }

        public int getAlbumID()
        {
            return this.albumId;
        }

        public void setYear(int year)
        {
            this.year = year;
        }

        public int getYear()
        {
            return this.year;
        }

        public String getArtist()
        {
            return this.artist;
        }

        public void setArtist(String artist)
        {
            this.artist = artist;
        }

        public String getTitle()
        {
            return this.title;
        }

        public void setTitle(String title)
        {
            this.title = title;
        }

        public double getPrice()
        {
            return this.price;
        }

        public void setPrice(double price)
        {
            this.price = price;
        }

        public string details()
        {
            return title + " by " + artist + " £" + price.ToString("##.00") + "\n";
        }


    }//class
}//NS
