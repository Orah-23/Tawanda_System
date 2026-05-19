using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Tawanda_System
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        const string conStr = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\DBLogin.mdf;Integrated Security=True";
        SqlConnection conn;
        SqlCommand cmd;
        SqlDataAdapter adap;
        SqlDataReader reader;

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                cbJobType.SelectedIndex = 0;
                conn = new SqlConnection(conStr);
                conn.Open();
                conn.Close();
            }
            catch (SqlException)
            {
                MessageBox.Show("Login Database connection unsuccessful");
            }

            txtUsername.Focus();
        }

        private bool isValid(string username, string password, string table)
        {
            bool isUsernameValid = false;
            bool isPasswordValid = false;

            conn.Open();

            string sql = $"SELECT * FROM {table}";

            cmd = new SqlCommand(sql, conn);

            adap = new SqlDataAdapter();
            adap.SelectCommand = cmd;

            reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                if (reader.GetValue(1).ToString() == username)
                {
                    isUsernameValid = true;

                    if (reader.GetValue(2).ToString() == password)
                    {
                        isPasswordValid = true;

                        reader.Close();
                        conn.Close();

                        return isUsernameValid && isPasswordValid;
                    }
                }
            }

            if (!isUsernameValid)
            {
                MessageBox.Show($"Username not found in the {table} database. Please enter the correct username.");
                txtUsername.Focus();
                txtUsername.SelectionStart = 0;
                txtUsername.SelectionLength = txtUsername.Text.Length;
            }
            else
            {
                if (!isPasswordValid)
                {
                    MessageBox.Show("Invalid password: please enter the correct passowrd.");
                    txtPassword.Focus();
                    txtPassword.SelectionStart = 0;
                    txtPassword.SelectionLength = txtPassword.Text.Length;
                }
            }

            reader.Close();
            conn.Close();

            return isUsernameValid && isPasswordValid;
        }


        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;
            string table = "";

            TawandaForm tawanda = new TawandaForm();

            if (cbJobType.SelectedItem.ToString() == "Manager")
            {
                table = "Managers";
            }
            else
            {
                table = "Administrators";
                tawanda.tcManager.TabPages.RemoveAt(2);
                tawanda.tcManager.TabPages.RemoveAt(2);
                tawanda.tcManager.TabPages.RemoveAt(2);
                tawanda.tcManager.TabPages.RemoveAt(2);
            }

            if (username == "")
            {
                MessageBox.Show("Please enter your username.");
                txtUsername.Focus();
            }
            else
            {
                if (password == "")
                {
                    MessageBox.Show("Please enter your password.");
                    txtPassword.Focus();
                }
                else
                {
                    bool isValidForm = isValid(username, password, table);

                    if (isValidForm)
                    {
                        tawanda.ShowDialog();
                    }
                }
            }
        }

        private void btnExitLogin_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
