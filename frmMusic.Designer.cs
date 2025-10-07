namespace APDPA2
{
    partial class frmMusic
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblOutput = new System.Windows.Forms.Label();
            this.lstAlbums = new System.Windows.Forms.ListBox();
            this.btnGetAlbums = new System.Windows.Forms.Button();
            this.btnDownload = new System.Windows.Forms.Button();
            this.btnCreate = new System.Windows.Forms.Button();
            this.rdoDepositCurrent = new System.Windows.Forms.RadioButton();
            this.rdoDepositSavings = new System.Windows.Forms.RadioButton();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rdoCreateCurrent = new System.Windows.Forms.RadioButton();
            this.rdoCreateSavings = new System.Windows.Forms.RadioButton();
            this.lblOutput1 = new System.Windows.Forms.Label();
            this.txtAccountBalance = new System.Windows.Forms.TextBox();
            this.txtAccountName = new System.Windows.Forms.TextBox();
            this.txtAccountNumber = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtDeposit = new System.Windows.Forms.TextBox();
            this.lblDeposit = new System.Windows.Forms.Label();
            this.btnDeposit = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.lblStatement = new System.Windows.Forms.Label();
            this.btnStatement = new System.Windows.Forms.Button();
            this.rdoCurrentStatement = new System.Windows.Forms.RadioButton();
            this.rdoSavingsStatement = new System.Windows.Forms.RadioButton();
            this.groupbox4 = new System.Windows.Forms.GroupBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.btnPlay = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.MyDownloads = new System.Windows.Forms.ListBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupbox4.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblOutput
            // 
            this.lblOutput.AutoSize = true;
            this.lblOutput.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOutput.Location = new System.Drawing.Point(3, 167);
            this.lblOutput.Name = "lblOutput";
            this.lblOutput.Size = new System.Drawing.Size(205, 15);
            this.lblOutput.TabIndex = 1;
            this.lblOutput.Text = "*********************************";
            // 
            // lstAlbums
            // 
            this.lstAlbums.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(105)))), ((int)(((byte)(105)))));
            this.lstAlbums.FormattingEnabled = true;
            this.lstAlbums.Location = new System.Drawing.Point(14, 74);
            this.lstAlbums.Name = "lstAlbums";
            this.lstAlbums.Size = new System.Drawing.Size(356, 498);
            this.lstAlbums.TabIndex = 4;
            // 
            // btnGetAlbums
            // 
            this.btnGetAlbums.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(209)))), ((int)(((byte)(86)))));
            this.btnGetAlbums.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGetAlbums.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGetAlbums.Location = new System.Drawing.Point(14, 18);
            this.btnGetAlbums.Name = "btnGetAlbums";
            this.btnGetAlbums.Size = new System.Drawing.Size(92, 54);
            this.btnGetAlbums.TabIndex = 5;
            this.btnGetAlbums.Text = "Get Albums";
            this.btnGetAlbums.UseVisualStyleBackColor = false;
            this.btnGetAlbums.Click += new System.EventHandler(this.btnGetAlbums_Click);
            // 
            // btnDownload
            // 
            this.btnDownload.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(209)))), ((int)(((byte)(86)))));
            this.btnDownload.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDownload.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDownload.Location = new System.Drawing.Point(112, 18);
            this.btnDownload.Name = "btnDownload";
            this.btnDownload.Size = new System.Drawing.Size(92, 54);
            this.btnDownload.TabIndex = 6;
            this.btnDownload.Text = "Download";
            this.btnDownload.UseVisualStyleBackColor = false;
            this.btnDownload.Click += new System.EventHandler(this.btnDownload_Click);
            // 
            // btnCreate
            // 
            this.btnCreate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(209)))), ((int)(((byte)(86)))));
            this.btnCreate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCreate.Location = new System.Drawing.Point(227, 10);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(166, 30);
            this.btnCreate.TabIndex = 7;
            this.btnCreate.Text = "Create Account";
            this.btnCreate.UseVisualStyleBackColor = false;
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // 
            // rdoDepositCurrent
            // 
            this.rdoDepositCurrent.AutoSize = true;
            this.rdoDepositCurrent.Checked = true;
            this.rdoDepositCurrent.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoDepositCurrent.Location = new System.Drawing.Point(9, 18);
            this.rdoDepositCurrent.Name = "rdoDepositCurrent";
            this.rdoDepositCurrent.Size = new System.Drawing.Size(80, 24);
            this.rdoDepositCurrent.TabIndex = 8;
            this.rdoDepositCurrent.TabStop = true;
            this.rdoDepositCurrent.Text = "Current";
            this.rdoDepositCurrent.UseVisualStyleBackColor = true;
            // 
            // rdoDepositSavings
            // 
            this.rdoDepositSavings.AutoSize = true;
            this.rdoDepositSavings.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoDepositSavings.Location = new System.Drawing.Point(98, 18);
            this.rdoDepositSavings.Name = "rdoDepositSavings";
            this.rdoDepositSavings.Size = new System.Drawing.Size(83, 24);
            this.rdoDepositSavings.TabIndex = 9;
            this.rdoDepositSavings.Text = "Savings";
            this.rdoDepositSavings.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(34, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(159, 24);
            this.label1.TabIndex = 10;
            this.label1.Text = "Account Number:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(119, 70);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(66, 24);
            this.label2.TabIndex = 12;
            this.label2.Text = "Name:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(103, 100);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(83, 24);
            this.label3.TabIndex = 14;
            this.label3.Text = "Balance:";
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(93)))), ((int)(((byte)(4)))));
            this.groupBox1.Controls.Add(this.rdoCreateCurrent);
            this.groupBox1.Controls.Add(this.rdoCreateSavings);
            this.groupBox1.Controls.Add(this.lblOutput1);
            this.groupBox1.Controls.Add(this.txtAccountBalance);
            this.groupBox1.Controls.Add(this.txtAccountName);
            this.groupBox1.Controls.Add(this.btnCreate);
            this.groupBox1.Controls.Add(this.txtAccountNumber);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.groupBox1.Location = new System.Drawing.Point(28, 10);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox1.Size = new System.Drawing.Size(421, 187);
            this.groupBox1.TabIndex = 18;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "BankAccount";
            // 
            // rdoCreateCurrent
            // 
            this.rdoCreateCurrent.AutoSize = true;
            this.rdoCreateCurrent.Checked = true;
            this.rdoCreateCurrent.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoCreateCurrent.Location = new System.Drawing.Point(9, 128);
            this.rdoCreateCurrent.Name = "rdoCreateCurrent";
            this.rdoCreateCurrent.Size = new System.Drawing.Size(80, 24);
            this.rdoCreateCurrent.TabIndex = 22;
            this.rdoCreateCurrent.TabStop = true;
            this.rdoCreateCurrent.Text = "Current";
            this.rdoCreateCurrent.UseVisualStyleBackColor = true;
            this.rdoCreateCurrent.CheckedChanged += new System.EventHandler(this.rdoCreateCurrent_CheckedChanged);
            // 
            // rdoCreateSavings
            // 
            this.rdoCreateSavings.AutoSize = true;
            this.rdoCreateSavings.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoCreateSavings.Location = new System.Drawing.Point(9, 158);
            this.rdoCreateSavings.Name = "rdoCreateSavings";
            this.rdoCreateSavings.Size = new System.Drawing.Size(83, 24);
            this.rdoCreateSavings.TabIndex = 23;
            this.rdoCreateSavings.Text = "Savings";
            this.rdoCreateSavings.UseVisualStyleBackColor = true;
            // 
            // lblOutput1
            // 
            this.lblOutput1.AutoSize = true;
            this.lblOutput1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOutput1.Location = new System.Drawing.Point(104, 165);
            this.lblOutput1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblOutput1.Name = "lblOutput1";
            this.lblOutput1.Size = new System.Drawing.Size(147, 13);
            this.lblOutput1.TabIndex = 20;
            this.lblOutput1.Text = "****************************";
            // 
            // txtAccountBalance
            // 
            this.txtAccountBalance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(174)))), ((int)(((byte)(88)))));
            this.txtAccountBalance.Location = new System.Drawing.Point(227, 106);
            this.txtAccountBalance.Margin = new System.Windows.Forms.Padding(2);
            this.txtAccountBalance.Name = "txtAccountBalance";
            this.txtAccountBalance.Size = new System.Drawing.Size(168, 20);
            this.txtAccountBalance.TabIndex = 18;
            // 
            // txtAccountName
            // 
            this.txtAccountName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(174)))), ((int)(((byte)(88)))));
            this.txtAccountName.Location = new System.Drawing.Point(227, 76);
            this.txtAccountName.Margin = new System.Windows.Forms.Padding(2);
            this.txtAccountName.Name = "txtAccountName";
            this.txtAccountName.Size = new System.Drawing.Size(168, 20);
            this.txtAccountName.TabIndex = 17;
            // 
            // txtAccountNumber
            // 
            this.txtAccountNumber.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(174)))), ((int)(((byte)(88)))));
            this.txtAccountNumber.Location = new System.Drawing.Point(227, 46);
            this.txtAccountNumber.Margin = new System.Windows.Forms.Padding(2);
            this.txtAccountNumber.Name = "txtAccountNumber";
            this.txtAccountNumber.Size = new System.Drawing.Size(168, 20);
            this.txtAccountNumber.TabIndex = 16;
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(93)))), ((int)(((byte)(4)))));
            this.groupBox2.Controls.Add(this.txtDeposit);
            this.groupBox2.Controls.Add(this.lblDeposit);
            this.groupBox2.Controls.Add(this.btnDeposit);
            this.groupBox2.Controls.Add(this.rdoDepositCurrent);
            this.groupBox2.Controls.Add(this.rdoDepositSavings);
            this.groupBox2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.groupBox2.Location = new System.Drawing.Point(28, 202);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox2.Size = new System.Drawing.Size(421, 78);
            this.groupBox2.TabIndex = 19;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "DepositMoney";
            // 
            // txtDeposit
            // 
            this.txtDeposit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(174)))), ((int)(((byte)(88)))));
            this.txtDeposit.Location = new System.Drawing.Point(108, 50);
            this.txtDeposit.Margin = new System.Windows.Forms.Padding(2);
            this.txtDeposit.Name = "txtDeposit";
            this.txtDeposit.Size = new System.Drawing.Size(90, 20);
            this.txtDeposit.TabIndex = 19;
            // 
            // lblDeposit
            // 
            this.lblDeposit.AutoSize = true;
            this.lblDeposit.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDeposit.Location = new System.Drawing.Point(200, 57);
            this.lblDeposit.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDeposit.Name = "lblDeposit";
            this.lblDeposit.Size = new System.Drawing.Size(97, 13);
            this.lblDeposit.TabIndex = 21;
            this.lblDeposit.Text = "******************";
            // 
            // btnDeposit
            // 
            this.btnDeposit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(209)))), ((int)(((byte)(86)))));
            this.btnDeposit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeposit.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeposit.Location = new System.Drawing.Point(9, 44);
            this.btnDeposit.Name = "btnDeposit";
            this.btnDeposit.Size = new System.Drawing.Size(94, 28);
            this.btnDeposit.TabIndex = 7;
            this.btnDeposit.Text = "Deposit";
            this.btnDeposit.UseVisualStyleBackColor = false;
            this.btnDeposit.Click += new System.EventHandler(this.btnDeposit_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(93)))), ((int)(((byte)(4)))));
            this.groupBox3.Controls.Add(this.lblStatement);
            this.groupBox3.Controls.Add(this.btnStatement);
            this.groupBox3.Controls.Add(this.rdoCurrentStatement);
            this.groupBox3.Controls.Add(this.rdoSavingsStatement);
            this.groupBox3.ForeColor = System.Drawing.SystemColors.ControlText;
            this.groupBox3.Location = new System.Drawing.Point(28, 284);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox3.Size = new System.Drawing.Size(426, 80);
            this.groupBox3.TabIndex = 20;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "CeckStatement";
            // 
            // lblStatement
            // 
            this.lblStatement.AutoSize = true;
            this.lblStatement.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatement.Location = new System.Drawing.Point(108, 61);
            this.lblStatement.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblStatement.Name = "lblStatement";
            this.lblStatement.Size = new System.Drawing.Size(62, 13);
            this.lblStatement.TabIndex = 22;
            this.lblStatement.Text = "***********";
            // 
            // btnStatement
            // 
            this.btnStatement.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(209)))), ((int)(((byte)(86)))));
            this.btnStatement.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStatement.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStatement.Location = new System.Drawing.Point(9, 46);
            this.btnStatement.Name = "btnStatement";
            this.btnStatement.Size = new System.Drawing.Size(94, 28);
            this.btnStatement.TabIndex = 20;
            this.btnStatement.Text = "Statement";
            this.btnStatement.UseVisualStyleBackColor = false;
            this.btnStatement.Click += new System.EventHandler(this.btnStatement_Click);
            // 
            // rdoCurrentStatement
            // 
            this.rdoCurrentStatement.AutoSize = true;
            this.rdoCurrentStatement.Checked = true;
            this.rdoCurrentStatement.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoCurrentStatement.Location = new System.Drawing.Point(9, 18);
            this.rdoCurrentStatement.Name = "rdoCurrentStatement";
            this.rdoCurrentStatement.Size = new System.Drawing.Size(80, 24);
            this.rdoCurrentStatement.TabIndex = 8;
            this.rdoCurrentStatement.TabStop = true;
            this.rdoCurrentStatement.Text = "Current";
            this.rdoCurrentStatement.UseVisualStyleBackColor = true;
            // 
            // rdoSavingsStatement
            // 
            this.rdoSavingsStatement.AutoSize = true;
            this.rdoSavingsStatement.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoSavingsStatement.Location = new System.Drawing.Point(94, 18);
            this.rdoSavingsStatement.Name = "rdoSavingsStatement";
            this.rdoSavingsStatement.Size = new System.Drawing.Size(83, 24);
            this.rdoSavingsStatement.TabIndex = 9;
            this.rdoSavingsStatement.Text = "Savings";
            this.rdoSavingsStatement.UseVisualStyleBackColor = true;
            // 
            // groupbox4
            // 
            this.groupbox4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(93)))), ((int)(((byte)(4)))));
            this.groupbox4.Controls.Add(this.lstAlbums);
            this.groupbox4.Controls.Add(this.btnGetAlbums);
            this.groupbox4.Controls.Add(this.btnDownload);
            this.groupbox4.Location = new System.Drawing.Point(458, 10);
            this.groupbox4.Margin = new System.Windows.Forms.Padding(2);
            this.groupbox4.Name = "groupbox4";
            this.groupbox4.Padding = new System.Windows.Forms.Padding(2);
            this.groupbox4.Size = new System.Drawing.Size(383, 583);
            this.groupbox4.TabIndex = 21;
            this.groupbox4.TabStop = false;
            this.groupbox4.Text = "MediaService";
            // 
            // groupBox5
            // 
            this.groupBox5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(93)))), ((int)(((byte)(4)))));
            this.groupBox5.Controls.Add(this.btnPlay);
            this.groupBox5.Controls.Add(this.btnSearch);
            this.groupBox5.Controls.Add(this.txtSearch);
            this.groupBox5.Controls.Add(this.MyDownloads);
            this.groupBox5.Controls.Add(this.lblOutput);
            this.groupBox5.Location = new System.Drawing.Point(28, 369);
            this.groupBox5.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox5.Size = new System.Drawing.Size(426, 224);
            this.groupBox5.TabIndex = 23;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "MediaAccount";
            // 
            // btnPlay
            // 
            this.btnPlay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(209)))), ((int)(((byte)(86)))));
            this.btnPlay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPlay.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPlay.Location = new System.Drawing.Point(4, 68);
            this.btnPlay.Name = "btnPlay";
            this.btnPlay.Size = new System.Drawing.Size(234, 68);
            this.btnPlay.TabIndex = 24;
            this.btnPlay.Text = "Play";
            this.btnPlay.UseVisualStyleBackColor = false;
            this.btnPlay.Click += new System.EventHandler(this.btnPlay_Click_1);
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(209)))), ((int)(((byte)(86)))));
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.Location = new System.Drawing.Point(4, 35);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(115, 27);
            this.btnSearch.TabIndex = 23;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(124, 40);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(2);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(114, 20);
            this.txtSearch.TabIndex = 8;
            // 
            // MyDownloads
            // 
            this.MyDownloads.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(105)))), ((int)(((byte)(105)))));
            this.MyDownloads.FormattingEnabled = true;
            this.MyDownloads.Location = new System.Drawing.Point(242, 14);
            this.MyDownloads.Name = "MyDownloads";
            this.MyDownloads.Size = new System.Drawing.Size(180, 199);
            this.MyDownloads.TabIndex = 7;
            // 
            // frmMusic
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(226)))), ((int)(((byte)(183)))));
            this.ClientSize = new System.Drawing.Size(878, 603);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupbox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "frmMusic";
            this.Text = "Form1";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupbox4.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label lblOutput;
        private System.Windows.Forms.ListBox lstAlbums;
        private System.Windows.Forms.Button btnGetAlbums;
        private System.Windows.Forms.Button btnDownload;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.RadioButton rdoDepositCurrent;
        private System.Windows.Forms.RadioButton rdoDepositSavings;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtAccountBalance;
        private System.Windows.Forms.TextBox txtAccountName;
        private System.Windows.Forms.TextBox txtAccountNumber;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.RadioButton rdoCurrentStatement;
        private System.Windows.Forms.RadioButton rdoSavingsStatement;
        private System.Windows.Forms.GroupBox groupbox4;
        private System.Windows.Forms.Button btnDeposit;
        private System.Windows.Forms.TextBox txtDeposit;
        private System.Windows.Forms.Button btnStatement;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.ListBox MyDownloads;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnPlay;
        private System.Windows.Forms.Label lblOutput1;
        private System.Windows.Forms.Label lblDeposit;
        private System.Windows.Forms.Label lblStatement;
        private System.Windows.Forms.RadioButton rdoCreateCurrent;
        private System.Windows.Forms.RadioButton rdoCreateSavings;
    }
}

