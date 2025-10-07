using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace APDPA2
{
    public partial class frmMusic : Form
    {
        
        private Savings savingsAccount;
        private Current currentAccount;
        private MediaAccount ma = new MediaAccount();
        private MediaService ms = new MediaService();
        private BankAccount ba1;

        public frmMusic()
        {
            OleDbConnection cn = DataAccess.openConnection();
            DataAccess.closeConnection(cn);
            InitializeComponent();
        }

        private void btnGetAlbums_Click(object sender, EventArgs e)
        {
            lstAlbums.Items.Clear();
            string[] detailsArray = ms.getAlbums();
            foreach (string details in detailsArray)
            {
                lstAlbums.Items.Add(details);
            }
        }

        private void btnDownload_Click(object sender, EventArgs e)
        {
            if (ba1 == null)
            {
                lblOutput.Text = "Please create an account first";
                return;
            }

            int index = lstAlbums.SelectedIndex;

            if (lstAlbums.Items.Count == 0 || index == -1)
            {
                lblOutput.Text = "Please select an album to download";
                return;
            }

            Album myAlbum = ms.downloadAlbum(index);
            double cost = myAlbum.getPrice();

            if (ba1.transfer(cost, ms))
            {
                lblOutput.Text = myAlbum.getTitle() + " is Downloaded\n";
                ma.addAlbum(myAlbum); 
            }
            else
            {
                lblOutput.Text = "Not enough funds - I cannot download the album\n";
                lblOutput.Text += "BA Balance: " + ba1.getBalance().ToString() + "\n";
            }

            MyDownloads.Items.Clear();
            Iterator it = ma.createIterator();

            while (it.hasMore())
            {
                AlbumNode alb = it.getNext();
                MyDownloads.Items.Add(alb.Name+" by "+alb.Artist) ;
                
            }
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            BankAccountFactory baf = new BankAccountFactory();

            if (rdoCreateCurrent.Checked)
            {
                currentAccount = (Current)baf.getAccount("Current", txtAccountNumber.Text, txtAccountName.Text, Convert.ToDouble(txtAccountBalance.Text));
                ba1 = currentAccount;
                lblOutput1.Text = "Current Account Created For "+ txtAccountName.Text + "!";
            }
            else if (rdoCreateSavings.Checked)
            {
                savingsAccount = (Savings)baf.getAccount("Savings", txtAccountNumber.Text, txtAccountName.Text, Convert.ToDouble(txtAccountBalance.Text));
                ba1 = savingsAccount;
                lblOutput1.Text = "Savings account Created For " + txtAccountName.Text+ "!";
            }

           
        }




        private void btnSearch_Click(object sender, EventArgs e)
        {
            Iterator it = ma.createIterator();
            string findName = txtSearch.Text;
            lblOutput.Text = "";
                        
            while (it.hasMore())
            {
                AlbumNode album = it.getNext();
                if (album.Name.Equals(findName, StringComparison.OrdinalIgnoreCase))
                {
                    lblOutput.Text = "Found: " + album.Name + " in the Downloads";
                    return;
                }
            }

            lblOutput.Text = "No album with that name found";
        }



        private void btnDeposit_Click(object sender, EventArgs e)
        {
            double money;
            BankAccountFactory baf;
            if (double.TryParse(txtDeposit.Text, out money))
            {
                if (rdoDepositCurrent.Checked)
                {
                    currentAccount.deposit(money); 
                    lblDeposit.Text = "Deposited into Current!";
                }
                else if (rdoDepositSavings.Checked)
                {
                    savingsAccount.deposit(money); 
                    lblDeposit.Text = "Deposited into Savings!";
                }
                else 
                {
                    lblOutput.Text = "Please select an account type.";
                    return;
                }

            }
        }

        private void btnStatement_Click(object sender, EventArgs e)
        {
            if (rdoCurrentStatement.Checked)
            {
                lblStatement.Text = "Current Balance:"+ currentAccount.getBalance() ;
            }
            else if (rdoSavingsStatement.Checked)
            {
                lblStatement.Text = "Savings Balance:"+ savingsAccount.getBalance();
            }
            
        }

       
       

        private void btnPlay_Click_1(object sender, EventArgs e)
        {
            if (MyDownloads.SelectedIndex != -1)
            {
                lblOutput.Text="Now playing:" + "\n" + MyDownloads.SelectedItem.ToString();
            }
            else
            {
                lblOutput.Text = "Select an album to play!";
            }
        }


        private void rdoCreateCurrent_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
//                lblOutput.Text += "BA Balance: " + ba1.getBalance().ToString() + "\n";
//lblOutput.Text += "MS Balance: " + ms.getBalance().ToString() + "\n";