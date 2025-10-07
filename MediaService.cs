using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APDPA2
{
    public class MediaService : IAccount
    {
        private Album[] albums;
        private int count = 0;
        private double balance;

        public double getBalance()
        {
            return balance;
        }

        public MediaService()
        {
            albums = DataAccess.getAlbums();
            count = albums.Length;
        }

        public MediaService(bool simulated)
        {
            if (simulated == true)
            {
                count = 5;
                albums = new Album[count];
                albums[0] = new Album(101, "Back in Black", "ACDC", 1986, 3.99);
                albums[1] = new Album(102, "Gold", "ABBA", 2001, 5.99);
                albums[2] = new Album(103, "Iron Maiden", "Iron Maiden", 1987, 2.99);
                albums[3] = new Album(104, "British Steel", "Judas Priest", 1990, 6.99);
                albums[4] = new Album(105, "Gold Edition", "Madonna", 1986, 4.99);
            }


        }

        public string getAlbumInfo(int index)
        {
            return albums[index].details();
        }

        public Album downloadAlbum(int index)
        {
            if (index >= 0 && index <= albums.Length)
            {
                return albums[index];
            }
            else
            {
                return null;
            }
        }

        public Album downloadAlbum(int index, IAccount bacc, double money)
        {
            if (index >= 0 && index <= albums.Length)
            {
                return albums[index];
            }
            else
            {
                return null;
            }
        }

        public string[] getAlbums()
        {
            string[] listDetails = new string[count];

            for (int index = 0; index < albums.Length; index++)
            {
                listDetails[index] = (index + 1).ToString()
                    + " >> " + albums[index].details();
            }

            return listDetails;

        }//getAlbums

        public void deposit(double money)
        {
            if (money > 0)
            balance = balance + money;
        }

        public bool withdraw(double money)
        {
            throw new NotImplementedException();
        }


    }//class
}//NS
