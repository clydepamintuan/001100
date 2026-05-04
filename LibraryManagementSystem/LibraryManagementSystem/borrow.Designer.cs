namespace LibraryManagementSystem
{
    partial class borrow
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
            panel1 = new Panel();
            panel2 = new Panel();
            txtBookID = new TextBox();
            btnReturn = new Button();
            button4 = new Button();
            btnRefresh = new Button();
            btnBorrow = new Button();
            panel3 = new Panel();
            button1 = new Button();
            txtSearch = new TextBox();
            dgvBorrowBooks = new DataGridView();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBorrowBooks).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(27, 67, 50);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 73);
            panel1.TabIndex = 1;
            // 
            // panel2
            // 
            panel2.BackColor = Color.DarkGreen;
            panel2.Controls.Add(txtBookID);
            panel2.Controls.Add(btnReturn);
            panel2.Controls.Add(button4);
            panel2.Controls.Add(btnRefresh);
            panel2.Controls.Add(btnBorrow);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(0, 73);
            panel2.Name = "panel2";
            panel2.Size = new Size(177, 377);
            panel2.TabIndex = 2;
            // 
            // txtBookID
            // 
            txtBookID.Location = new Point(12, 76);
            txtBookID.Name = "txtBookID";
            txtBookID.Size = new Size(151, 23);
            txtBookID.TabIndex = 4;
            // 
            // btnReturn
            // 
            btnReturn.Location = new Point(32, 171);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(118, 37);
            btnReturn.TabIndex = 3;
            btnReturn.Text = "RETURN";
            btnReturn.UseVisualStyleBackColor = true;
            btnReturn.Click += btnReturn_Click;
            // 
            // button4
            // 
            button4.Location = new Point(96, 328);
            button4.Name = "button4";
            button4.Size = new Size(75, 37);
            button4.TabIndex = 2;
            button4.Text = "button4";
            button4.UseVisualStyleBackColor = true;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(0, 6);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(116, 23);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "REFRESH";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnBorrow
            // 
            btnBorrow.Location = new Point(32, 116);
            btnBorrow.Name = "btnBorrow";
            btnBorrow.Size = new Size(118, 37);
            btnBorrow.TabIndex = 0;
            btnBorrow.Text = "BORROW";
            btnBorrow.UseVisualStyleBackColor = true;
            btnBorrow.Click += btnBorrow_Click;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(30, 47, 47);
            panel3.Controls.Add(button1);
            panel3.Controls.Add(txtSearch);
            panel3.Controls.Add(dgvBorrowBooks);
            panel3.Dock = DockStyle.Bottom;
            panel3.Location = new Point(177, 73);
            panel3.Name = "panel3";
            panel3.Size = new Size(623, 377);
            panel3.TabIndex = 3;
            // 
            // button1
            // 
            button1.Location = new Point(26, 17);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 2;
            button1.Text = "SEARCH";
            button1.UseVisualStyleBackColor = true;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(133, 17);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(478, 23);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += textBox1_TextChanged;
            // 
            // dgvBorrowBooks
            // 
            dgvBorrowBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBorrowBooks.Location = new Point(0, 55);
            dgvBorrowBooks.Name = "dgvBorrowBooks";
            dgvBorrowBooks.Size = new Size(623, 298);
            dgvBorrowBooks.TabIndex = 0;
            // 
            // borrow
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "borrow";
            Text = "borrow";
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBorrowBooks).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private DataGridView dgvBorrowBooks;
        private Button button1;
        private TextBox txtSearch;
        private TextBox txtBookID;
        private Button btnReturn;
        private Button button4;
        private Button btnRefresh;
        private Button btnBorrow;
    }
}