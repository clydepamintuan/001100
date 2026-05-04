using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    public partial class borrow : Form
    {
        public borrow()
        {
            InitializeComponent();
            LoadBooks();
        }

        private void LoadBooks()
        {
            using (MySqlConnection con = DBConnection.GetConnection())
            {
                con.Open();

                string query = "SELECT * FROM books";
                MySqlDataAdapter da = new MySqlDataAdapter(query, con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvBorrowBooks.DataSource = dt;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            using (MySqlConnection con = DBConnection.GetConnection())
            {
                con.Open();

                string query = @"SELECT * FROM books 
                         WHERE title LIKE @search 
                         OR author LIKE @search 
                         OR category LIKE @search 
                         OR status LIKE @search";

                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@search", "%" + txtSearch.Text + "%");

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvBorrowBooks.DataSource = dt;
            }
        }

        private void btnBorrow_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBookID.Text))
            {
                MessageBox.Show("Please enter Book ID");
                return;
            }

            using (MySqlConnection con = DBConnection.GetConnection())
            {
                con.Open();

                // CHECK STATUS
                string checkQuery = "SELECT status FROM books WHERE id=@id";
                MySqlCommand checkCmd = new MySqlCommand(checkQuery, con);
                checkCmd.Parameters.AddWithValue("@id", txtBookID.Text);

                object result = checkCmd.ExecuteScalar();

                if (result == null)
                {
                    MessageBox.Show("Book not found!");
                    return;
                }

                string status = result.ToString();

                if (status == "Borrowed")
                {
                    MessageBox.Show("Book already borrowed!");
                    return;
                }

                // UPDATE TO BORROWED
                string query = "UPDATE books SET status='Borrowed' WHERE id=@id";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", txtBookID.Text);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Book Borrowed Successfully!");
            LoadBooks();
            txtBookID.Clear();
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBookID.Text))
            {
                MessageBox.Show("Please enter Book ID");
                return;
            }

            using (MySqlConnection con = DBConnection.GetConnection())
            {
                con.Open();

                string checkQuery = "SELECT status FROM books WHERE id=@id";
                MySqlCommand checkCmd = new MySqlCommand(checkQuery, con);
                checkCmd.Parameters.AddWithValue("@id", txtBookID.Text);

                object result = checkCmd.ExecuteScalar();

                if (result == null)
                {
                    MessageBox.Show("Book not found!");
                    return;
                }

                string status = result.ToString();

                if (status == "Available")
                {
                    MessageBox.Show("This book is already returned!");
                    return;
                }

                string query = "UPDATE books SET status='Available' WHERE id=@id";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", txtBookID.Text);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Book Returned Successfully!");
            LoadBooks();
            txtBookID.Clear();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadBooks();
        }
    }
}

