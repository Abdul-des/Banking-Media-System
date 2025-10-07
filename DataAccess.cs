using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Data;
using System.Diagnostics;
using System.Text;
using System.Threading.Tasks;

namespace APDPA2
{
    internal class DataAccess
    {
        public static OleDbConnection openConnection()
        {
            String conStr = @"Provider=MicroSoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|MusicCharts.accdb";

            try
            {
                OleDbConnection con = new OleDbConnection(conStr);
                con.Open();
                return con;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                return null;
            }

        }//openConnection


        public static void closeConnection(OleDbConnection con)
        {
            con.Close();
        }//closeConnection


        public static Album[] getAlbums()
        {
            Album[] albums;
            OleDbConnection cn = openConnection();
            String sqlStr2 = "SELECT * FROM tblMusicAlbums";
            String sqlStr1 = "SELECT COUNT(*) FROM tblMusicAlbums";

            OleDbCommand cmd = new OleDbCommand(sqlStr1, cn);
            int count = Convert.ToInt32(cmd.ExecuteScalar());

            //create array
            albums = new Album[count];
            cmd = new OleDbCommand(sqlStr2, cn);
            OleDbDataReader reader = cmd.ExecuteReader();
            int index = 0;

            while (reader.Read())
            {
                Album obj = new Album();
                obj.setTitle(reader["title"].ToString());
                obj.setArtist(reader["artist"].ToString());
                obj.setYear(Convert.ToInt32(reader["year"]));
                obj.setAlbumID(Convert.ToInt32(reader["id"]));
                obj.setPrice(Convert.ToDouble(reader["price"]));
                albums[index] = obj;
                index++;
            }

            reader.Close();
            closeConnection(cn);
            return albums;

        }//getStudents

    }//class
}//NS
