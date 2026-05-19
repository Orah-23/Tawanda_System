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
using System.Text.RegularExpressions;

namespace Tawanda_System
{
    public partial class TawandaForm : Form
    {
        public TawandaForm()
        {
            InitializeComponent();
        }

        const string conStr = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\DBTawanda.mdf;Integrated Security=True";
        SqlConnection conn;
        SqlCommand cmd;
        SqlDataAdapter adap;
        SqlDataReader reader;
        DataSet ds;

        private void displayChildren()
        {
            try
            {
                conn.Open();

                string sql = "SELECT Child_ID, Child_LName, Child_FName, ID_Number, Arrival_Date FROM Children";

                cmd = new SqlCommand(sql, conn);

                adap = new SqlDataAdapter();
                adap.SelectCommand = cmd;

                ds = new DataSet();

                adap.Fill(ds, "Children");

                dgChildren.DataSource = ds;
                dgChildren.DataMember = "Children";

                conn.Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Could not display children data. Please alert the admin. " + ex);
            }
            finally
            {
                conn.Close();
            }
        }

        private void displayDonationTypes()
        {
            try
            {
                conn.Open();

                string sql = "SELECT * FROM Donation_Types";

                cmd = new SqlCommand(sql, conn);

                adap = new SqlDataAdapter();
                adap.SelectCommand = cmd;

                ds = new DataSet();

                adap.Fill(ds, "Donation_Types");

                dgDonationTypes.DataSource = ds;
                dgDonationTypes.DataMember = "Donation_Types";
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Could not display donation types. Please alert the admin. " + ex);
            }
            finally
            {
                conn.Close();
            }
        }

        private void displayAcceptOrRejectData()
        {
            try
            {
                conn.Open();

                string sql = "SELECT Child_ID, Child_LName, Child_FName, ID_Number, Arrival_Date FROM Children WHERE Accepted_YN IS NULL";

                cmd = new SqlCommand(sql, conn);

                adap = new SqlDataAdapter();
                adap.SelectCommand = cmd;

                ds = new DataSet();

                adap.Fill(ds, "Children");

                dgDecide.DataSource = ds;
                dgDecide.DataMember = "Children";
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Could not display children data. Please alert the admin. " + ex);
            }
            finally
            {
                conn.Close();
            }
        }

        private void displayTerminateData()
        {
            try
            {
                conn.Open();

                string sql = "SELECT Child_ID, Child_LName, Child_FName, ID_Number, Arrival_Date, Accepted_YN FROM Children " +
                    "WHERE Accepted_YN = 'True' AND Departure_Date IS NULL ORDER BY ID_Number ASC";

                cmd = new SqlCommand(sql, conn);

                adap = new SqlDataAdapter();
                adap.SelectCommand = cmd;

                ds = new DataSet();

                adap.Fill(ds, "Children");

                dgTerminate.DataSource = ds;
                dgTerminate.DataMember = "Children";
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Could not display children data. Please alert the admin. " + ex);
            }
            finally
            {
                conn.Close();
            }
        }

        private void displayChildrenReport(string sql)
        {
            lstReport.Items.Clear();

            try
            {
                int count = 0;
                conn.Open();

                cmd = new SqlCommand(sql, conn);

                adap = new SqlDataAdapter();
                adap.SelectCommand = cmd;

                reader = cmd.ExecuteReader();

                lstReport.Items.Add("ID".PadRight(8) +
                        "Last Name".PadRight(18) +
                        "First Name".PadRight(18) +
                        "ID Number".PadRight(15) +
                        "Arrival Date".PadRight(15) +
                        "Accepted".PadRight(10) +
                        "Departure Date".PadRight(15));
                lstReport.Items.Add("____________________________________________________________________________________________________");

                while (reader.Read())
                {
                    string id = reader.GetValue(0).ToString().PadRight(8);
                    string lName = reader.GetValue(1).ToString().Trim().PadRight(18);
                    string fName = reader.GetValue(2).ToString().Trim().PadRight(18);
                    string idNum = reader.GetValue(3).ToString().Trim().PadRight(15);
                    string arrivalDate = reader.IsDBNull(4) ? "None".PadRight(15) : ((DateTime)reader.GetValue(4)).ToShortDateString().PadRight(15);
                    string accepted = reader.IsDBNull(5) ? "None".PadRight(10) : (reader.GetBoolean(5) ? "Yes" : "No").PadRight(10);
                    string departureDate = reader.IsDBNull(6) ? "None".PadRight(15) : ((DateTime)reader.GetValue(6)).ToShortDateString().PadRight(15);

                    lstReport.Items.Add($"{id}{lName}{fName}{idNum}{arrivalDate}{accepted}{departureDate}");
                    count++;
                }

                lstReport.Items.Add("");
                lstReport.Items.Add("\t\t\t\t\t Total Rows: " + count);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Could not display children data. Please alert the admin. " + ex);
            }
            finally
            {
                reader.Close();
                conn.Close();
            }
        }

        private void addRecord(string sql)
        {
            try
            {
                conn.Open();

                cmd = new SqlCommand(sql, conn);

                cmd.ExecuteNonQuery();
            }
            catch (SqlException)
            {
                MessageBox.Show("Failed to add information to the database.");
            }
            finally
            {
                conn.Close();
            }
        }

        private void deleteRecord(int id, string sql)
        {
            try
            {
                conn.Open();

                cmd = new SqlCommand(sql, conn);

                cmd.ExecuteNonQuery();

                conn.Close();
            }
            catch (SqlException)
            {
                MessageBox.Show("Failed to delete information to the database.");
            }
            finally
            {
                conn.Close();
            }
        }

        private void loadChildID()
        {
            cbUpdateChildID.Items.Clear();
            cbDeleteChildID.Items.Clear();

            try
            {
                conn.Open();

                string sql = "SELECT Child_ID FROM Children";

                cmd = new SqlCommand(sql, conn);

                adap = new SqlDataAdapter();
                adap.SelectCommand = cmd;

                reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    cbUpdateChildID.Items.Add(reader.GetValue(0));
                    cbDeleteChildID.Items.Add(reader.GetValue(0));
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Could not load child id's. Please alert the admin. " + ex);
            }
            finally
            {
                reader.Close();
                conn.Close();
            }
        }

        private void loadDonationT_IDs()
        {
            cbUpdateDonationT_ID.Items.Clear();
            cbDeleteDonationT_ID.Items.Clear();
            cbReceiveDescription.Items.Clear();

            try
            {
                conn.Open();

                string sql = "SELECT DonationT_ID, Description FROM Donation_Types";

                cmd = new SqlCommand(sql, conn);

                adap = new SqlDataAdapter();
                adap.SelectCommand = cmd;

                reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    cbUpdateDonationT_ID.Items.Add(reader.GetValue(0));
                    cbDeleteDonationT_ID.Items.Add(reader.GetValue(0));
                    cbReceiveDescription.Items.Add(reader.GetValue(1));
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Could not load donation type data. Please alert the admin. " + ex);
            }
            finally
            {
                reader.Close();
                conn.Close();
            }
        }

        private void loadDecideChildID()
        {
            cbDecide.Items.Clear();

            try
            {
                conn.Open();

                string sql = "SELECT Child_ID FROM Children WHERE Accepted_YN IS NULL";

                cmd = new SqlCommand(sql, conn);

                adap = new SqlDataAdapter();
                adap.SelectCommand = cmd;

                reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    cbDecide.Items.Add(reader.GetValue(0));
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Could not load child id's. Please alert the admin. "+ ex);
            }
            finally
            {
                reader.Close();
                conn.Close();
            }
        }

        private void loadTerminateChildID()
        {
            cbTerminateChildID.Items.Clear();

            conn.Open();

            string sql = "SELECT Child_ID FROM Children WHERE Accepted_YN = 'True' AND Departure_Date IS NULL";

            cmd = new SqlCommand(sql, conn);

            adap = new SqlDataAdapter();
            adap.SelectCommand = cmd;

            reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                cbTerminateChildID.Items.Add(reader.GetValue(0));
            }

            reader.Close();
            conn.Close();
        }

        private void loadCharts()
        {
            int year1 = 0;
            int year2 = 0;
            int year3 = 0;
            int year4 = 0;
            int year5 = 0;

            try
            {
                conn = new SqlConnection(conStr);
                conn.Open();

                DateTime startDate = DateTime.Today.AddYears(-4);
                DateTime endDate = DateTime.Today;

                string sql = $"SELECT Arrival_Date FROM Children WHERE Arrival_Date BETWEEN '{startDate}' AND '{endDate}'";

                cmd = new SqlCommand(sql, conn);

                adap = new SqlDataAdapter();
                adap.SelectCommand = cmd;

                reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    DateTime date = (DateTime)reader.GetValue(0);

                    if (date.Year == DateTime.Today.AddYears(-4).Year)
                    {
                        year1++;
                    }
                    else if (date.Year == DateTime.Today.AddYears(-3).Year)
                    {
                        year2++;
                    }
                    else if (date.Year == DateTime.Today.AddYears(-2).Year)
                    {
                        year3++;
                    }
                    else if (date.Year == DateTime.Today.AddYears(-1).Year)
                    {
                        year4++;
                    }
                    else if (date.Year == DateTime.Today.Year)
                    {
                        year5++;
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Could not load charts. Please alert the admin." + ex);
            }
            finally
            {
                reader.Close();
                conn.Close();
            }

            int year = DateTime.Today.Year;

            crtColumn.Series["Children"].Points.AddXY((year - 4), year1);
            crtColumn.Series["Children"].Points.AddXY((year - 3), year2);
            crtColumn.Series["Children"].Points.AddXY((year - 2), year3);
            crtColumn.Series["Children"].Points.AddXY((year - 1), year4);
            crtColumn.Series["Children"].Points.AddXY((year), year5);
        }

        private void decide(bool decider)
        {
            if (cbDecide.SelectedItem != null && int.TryParse(cbDecide.SelectedItem.ToString(), out int id))
            {
                try
                {
                    conn.Open();

                    string sql = $"UPDATE Children SET Accepted_YN = '{decider}' WHERE Child_ID = {id}";

                    cmd = new SqlCommand(sql, conn);

                    cmd.ExecuteNonQuery();

                    conn.Close();

                    loadChildID();
                    displayChildren();
                    loadDecideChildID();
                    displayAcceptOrRejectData();
                    loadTerminateChildID();
                    displayTerminateData();

                    cbDecide.SelectedItem = null;
                    txtDecideLastName.Text = "";
                    txtDecideFirstName.Text = "";
                    txtDecideIdNumber.Text = "";
                    txtDecideArrivalDate.Text = "";

                    cbDecide.Focus();

                    if (decider)
                    {
                        MessageBox.Show("Child accepted successfully.");
                    }
                    else
                    {
                        MessageBox.Show("Child rejected successfully.");
                    }
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Could not accept or reject child. Please alert the admin. " + ex);
                }
                finally
                {
                    conn.Close();
                }
            }
            else
            {
                MessageBox.Show("Please select a child id.");
            }
        }

        private void removeChild(DateTime date)
        {
            if (cbTerminateChildID.SelectedItem != null && int.TryParse(cbTerminateChildID.SelectedItem.ToString(), out int id))
            {
                try
                {
                    conn.Open();

                    string sql = $"UPDATE Children SET Departure_Date = '{date}' WHERE Child_ID = {id}";

                    cmd = new SqlCommand(sql, conn);

                    cmd.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Could not remove child. Please alert the admin. " + ex);
                }
                finally
                {
                    conn.Close();
                }

                loadTerminateChildID();
                displayTerminateData();
                displayChildren();

                cbTerminateChildID.SelectedItem = null;
                txtTerminateLastName.Text = "";
                txtTerminateFirstName.Text = "";
                txtTerminateIdNumber.Text = "";
                txtTerminateArrivalDate.Text = "";
                txtTerminateAccepted.Text = "";

                dpTerminateDeparture_Date.Value = DateTime.Today;

                cbDecide.Focus();
            }
            else
            {
                MessageBox.Show("Please select a child id.");
            }
        }

        private int getForeignKey(string sql)
        {
            try
            {
                conn.Open();
                int fk = 0;

                cmd = new SqlCommand(sql, conn);

                adap = new SqlDataAdapter();
                adap.SelectCommand = cmd;

                reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    fk = int.Parse(reader.GetValue(0).ToString());
                }

                return fk;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Could not read the foreign key. Please alert the admin" + ex);
            }
            finally
            {
                reader.Close();
                conn.Close();
            }

            return -1;
        }

        private string Capitalize(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            return char.ToUpper(input[0]) + input.Substring(1).ToLower();
        }

        private void ManagerForm_Load(object sender, EventArgs e)
        {
            try
            {
                conn = new SqlConnection(conStr);

                dpArrivalDate.Value = DateTime.Today;
                dpUpdateArrivalDate.Value = DateTime.Today;
                dpTerminateDeparture_Date.Value = DateTime.Today;

                displayChildren();
                displayDonationTypes();
                displayAcceptOrRejectData();
                displayTerminateData();
                loadDonationT_IDs();
                loadChildID();
                loadDecideChildID();
                loadTerminateChildID();
                loadCharts();

                radReportLastNameAsc.Checked = true;
                dpStartDate.Value = DateTime.Today;
                dpEndDate.Value = DateTime.Today;
            }
            catch (SqlException)
            {
                MessageBox.Show("Tawanda Database connection unsuccessful");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (cbDeleteChildID.SelectedItem == null)
            {
                MessageBox.Show("Please select the Child ID to delete.");
                return;
            }
            int.TryParse(cbDeleteChildID.SelectedItem.ToString(), out int id);
            string sql = $"DELETE FROM Children WHERE Child_ID = '{id}'";

            deleteRecord(id, sql);
            MessageBox.Show("Child deleted successfully.");

            loadChildID();
            displayChildren();
            loadDecideChildID();
            displayAcceptOrRejectData();
            loadTerminateChildID();
            loadCharts();
            displayTerminateData();

            cbUpdateChildID.SelectedItem = null;
            cbUpdateChildID.Focus();   
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            string lastName = txtLastName.Text;
            string firstName = txtFirstName.Text;
            string id = txtIDNumber.Text;
            String sql = "";
            DateTime date = dpArrivalDate.Value;

            bool isLastNameValid = lastName.All(Char.IsLetter) && lastName.Length >= 2;
            bool isFirstNameValid = firstName.All(Char.IsLetter) && firstName.Length >= 2;
            bool isIdValid = !string.IsNullOrEmpty(id) && id.Length == 13 && id.All(Char.IsDigit);

            if (isLastNameValid)
            {
                if (isFirstNameValid)
                {
                    if (isIdValid)
                    {
                        sql = "INSERT INTO Children (Child_LName, Child_FName, ID_Number, Arrival_Date) " +
                            $"VALUES ('{Capitalize(lastName)}', '{Capitalize(firstName)}', '{id}', '{date}')";
                        addRecord(sql);
                        MessageBox.Show("Child added successfully.");
                        loadChildID();
                        loadDecideChildID();
                        displayAcceptOrRejectData();
                        displayChildren();
                        loadTerminateChildID();
                        loadCharts();
                        displayTerminateData();
                        txtLastName.Text = "";
                        txtFirstName.Text = "";
                        txtIDNumber.Text = "";
                        dpArrivalDate.Value = DateTime.Today;

                        txtLastName.Focus();
                    }
                    else
                    {
                        MessageBox.Show("Invalid id: please enter the id number.");
                        txtIDNumber.Focus();
                        txtIDNumber.SelectionStart = 0;
                        txtIDNumber.SelectionLength = txtIDNumber.Text.Length;
                    }
                }
                else
                {
                    MessageBox.Show("Please enter the correct first name. Only letters allowed.");
                    txtFirstName.Focus();
                    txtFirstName.SelectionStart = 0;
                    txtFirstName.SelectionLength = txtFirstName.Text.Length;
                }
            }
            else
            {
                MessageBox.Show("Please enter the correct last name. Only letters allowed.");
                txtLastName.Focus();
                txtLastName.SelectionStart = 0;
                txtLastName.SelectionLength = txtLastName.Text.Length;
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (cbUpdateChildID.SelectedItem == null)
            {
                MessageBox.Show("Please select a Child ID to update.");
                return;
            }

            if (txtUpdateLastName.Text == "" || txtUpdateFirstName.Text == "" ||
                txtUpdateIdNumber.Text == "")
            {
                MessageBox.Show("Please fill in all the fields.");
                return;
            }

            try
            {
                conn.Open();

                DateTime date = dpUpdateArrivalDate.Value;
                int.TryParse(cbUpdateChildID.SelectedItem.ToString(), out int id);

                string sql = $"UPDATE Children SET Child_LName = '{Capitalize(txtUpdateLastName.Text)}', Child_FName ='{Capitalize(txtUpdateFirstName.Text)}', " + 
                    $"ID_Number = '{txtUpdateIdNumber.Text}', Arrival_Date = '{date}' WHERE Child_ID = {id}";

                cmd = new SqlCommand(sql, conn);

                cmd.ExecuteNonQuery();

                conn.Close();

                MessageBox.Show("Child updated successfully.");

                cbUpdateChildID.SelectedItem = null;
                txtUpdateLastName.Text = "";
                txtUpdateFirstName.Text = "";
                txtUpdateIdNumber.Text = "";
                dpUpdateArrivalDate.Value = DateTime.Today;

                displayChildren();
                displayAcceptOrRejectData();
                displayTerminateData();

                cbUpdateChildID.Focus();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Failed to update child information: " + ex.Message);
            }
            finally
            {
                conn.Close();
                displayChildren();
            }
        }

        private void cbUpdateChildID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbUpdateChildID.SelectedItem != null && 
                int.TryParse(cbUpdateChildID.SelectedItem.ToString(), out int id))
            {
                try
                {
                    conn.Open();

                    string sql = $"SELECT Child_LName, Child_FName, ID_Number, Arrival_Date FROM Children WHERE Child_ID = {id}";

                    cmd = new SqlCommand(sql, conn);

                    adap = new SqlDataAdapter();
                    adap.SelectCommand = cmd;

                    reader = cmd.ExecuteReader();

                
                        if (reader.Read())
                        {
                            txtUpdateLastName.Text = reader.GetValue(0).ToString();
                            txtUpdateFirstName.Text = reader.GetValue(1).ToString();
                            txtUpdateIdNumber.Text = reader.GetValue(2).ToString();
                            dpUpdateArrivalDate.Value = (DateTime)reader.GetValue(3);
                        }
                        else
                        {
                            MessageBox.Show("No chid data found.");
                        }
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Something went wrong with reading the child data. Please alert the admin. " + ex.Message);
                }
                finally
                {
                    reader.Close();
                    conn.Close();
                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void tpDonationTypes_Click(object sender, EventArgs e)
        {
            displayDonationTypes();
            loadDonationT_IDs();
        }

        private void btnUpdateDonationType_Click(object sender, EventArgs e)
        {
            if (cbUpdateDonationT_ID.SelectedItem != null)
            {
                if (txtUpdateDescription.Text != "")
                {
                    try
                    {
                        conn.Open();
                        int.TryParse(cbUpdateDonationT_ID.SelectedItem.ToString(), out int id);

                        string sql = $"UPDATE Donation_Types SET Description = '{txtUpdateDescription.Text}' " +
                            $" WHERE DonationT_ID = {id}";

                        cmd = new SqlCommand(sql, conn);

                        cmd.ExecuteNonQuery();
                    }
                    catch (SqlException)
                    {
                        MessageBox.Show("Could not update donation type successfully");
                    }
                    finally
                    {
                        conn.Close();
                    }

                    MessageBox.Show("Donation type updated successfully.");
                    displayDonationTypes();
                    loadDonationT_IDs();

                    cbUpdateDonationT_ID.SelectedItem = null;
                    txtUpdateDescription.Text = "";

                    cbUpdateDonationT_ID.Focus();
                }
                else
                {
                    MessageBox.Show("Please fill in the description.");
                }
            }
            else
            {
                MessageBox.Show("Please select the donation type id.");
            }
        }

        private void cbUpdateDonationT_ID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbUpdateDonationT_ID.SelectedItem != null &&
                int.TryParse(cbUpdateDonationT_ID.SelectedItem.ToString(), out int id))
            {
                try
                {
                    conn.Open();

                    string sql = $"SELECT Description FROM Donation_Types WHERE DonationT_ID = {id}";

                    cmd = new SqlCommand(sql, conn);

                    adap = new SqlDataAdapter();
                    adap.SelectCommand = cmd;

                    reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        txtUpdateDescription.Text = reader.GetValue(0).ToString();
                    }
                }
                catch (SqlException)
                {
                    MessageBox.Show("No description found.");
                }
                finally
                {
                    reader.Close();
                    conn.Close();
                }
            }
        }

        private void btnDeleteDonationType_Click(object sender, EventArgs e)
        {
            if (cbDeleteDonationT_ID.SelectedItem != null)
            {
                int.TryParse(cbDeleteDonationT_ID.SelectedItem.ToString(), out int id);
                string sql = $"DELETE FROM Donation_Types WHERE DonationT_ID = '{id}'";

                deleteRecord(id, sql);
                MessageBox.Show("Donation type deleted successfully.");
                cbDeleteDonationT_ID.SelectedItem = null;
                cbDeleteDonationT_ID.Focus();

                displayDonationTypes();
                loadDonationT_IDs();

                cbDeleteDonationT_ID.Focus();
            }
            else
            {
                MessageBox.Show("Please select the donation type id.");
            }
        }

        private void btnAddDonationType_Click(object sender, EventArgs e)
        {
            string description = txtAddDescription.Text;
            string sql = "";

            if (description != "")
            {
                sql = "INSERT INTO Donation_Types(Description) " +
                            $"VALUES ('{Capitalize(description)}')";
                addRecord(sql);
                MessageBox.Show("Donation type added successfully.");

                loadDonationT_IDs();
                displayDonationTypes();

                txtAddDescription.Text = "";
                txtAddDescription.Focus();
            }
            else
            {
                MessageBox.Show("Please fill in the description.");
            }
        }

        private void btnAccept_Click(object sender, EventArgs e)
        {
            decide(true);
        }

        private void btnReject_Click(object sender, EventArgs e)
        {
            decide(false);
        }

        private void cbDecide_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbDecide.SelectedItem != null && int.TryParse(cbDecide.SelectedItem.ToString(), out int id))
            {
                try
                {
                    conn.Open();

                    string sql = $"SELECT Child_LName, Child_FName, ID_Number, Arrival_Date " +
                        $"FROM Children WHERE Child_ID = {id}";

                    cmd = new SqlCommand(sql, conn);

                    adap = new SqlDataAdapter();
                    adap.SelectCommand = cmd;

                    reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        txtDecideLastName.Text = reader.GetValue(0).ToString();
                        txtDecideFirstName.Text = reader.GetValue(1).ToString();
                        txtDecideIdNumber.Text = reader.GetValue(2).ToString();
                        txtDecideArrivalDate.Text = ((DateTime)reader.GetValue(3)).ToShortDateString();
                    }
                }
                catch (SqlException)
                {
                    MessageBox.Show("There is no child data in the database.");
                }
                finally
                {
                    reader.Close();
                    conn.Close();
                }
            }
        }

        private void cbTerminateChildID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbTerminateChildID.SelectedItem != null && int.TryParse(cbTerminateChildID.SelectedItem.ToString(), out int id))
            {
                try
                {
                    conn.Open();

                    string sql = $"SELECT Child_LName, Child_FName, ID_Number, Arrival_Date, Accepted_YN " +
                        $"FROM Children WHERE Child_ID = {id}";

                    cmd = new SqlCommand(sql, conn);

                    adap = new SqlDataAdapter();
                    adap.SelectCommand = cmd;

                    reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        txtTerminateLastName.Text = reader.GetValue(0).ToString();
                        txtTerminateFirstName.Text = reader.GetValue(1).ToString();
                        txtTerminateIdNumber.Text = reader.GetValue(2).ToString();
                        txtTerminateArrivalDate.Text = ((DateTime)reader.GetValue(3)).ToShortDateString();
                        txtTerminateAccepted.Text = (reader.IsDBNull(4) ? "None" : (reader.GetBoolean(4) ? "Yes" : "No"));
                    }
                }
                catch (SqlException)
                {
                    MessageBox.Show("Could not load child data");
                }
                finally
                {
                    reader.Close();
                    conn.Close();
                }
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            DateTime date = dpTerminateDeparture_Date.Value;
            removeChild(date);
        }

        private void btnReceive_Click(object sender, EventArgs e)
        {
            string lastName = lblSponsorLastName.Text;
            string firstName = lblSponsorFirstName.Text;
            string phoneNum = txtSponsorPhoneNumber.Text;
            string emailAddr = txtSponsorEmailAddress.Text;
            bool isEmailAddrValid = Regex.IsMatch(emailAddr, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            bool isPhoneNumberValid = phoneNum.All(Char.IsDigit) && phoneNum.Length == 10;
            bool isLastNameValid = lastName.All(Char.IsLetter) && lastName.Length >= 2;
            bool isFirstNameValid = firstName.All(Char.IsLetter) && firstName.Length >= 2;

            if (isLastNameValid)
            {
                if (isFirstNameValid)
                {
                    if (isEmailAddrValid)
                    {
                        if (isPhoneNumberValid)
                        {
                            if (cbReceiveDescription.SelectedItem != null)
                            {
                                if (nudReceiveAmount.Value != 0)
                                {
                                    int fk1 = 0, fk2;
                                    string sql;
                                    DateTime date = dpReceiveDate.Value;

                                    sql = $"SELECT Sponsor_ID FROM Sponsors WHERE Sponsor_LName = '{Capitalize(lastName)}' AND Sponsor_FName = '{Capitalize(firstName)}'" +
                                        $"AND Sponsor_EmailAddr = '{emailAddr.ToLower()}'";
                                    fk1 = getForeignKey(sql);

                                    if (fk1 == 0)
                                    {
                                        sql = "INSERT INTO Sponsors(Sponsor_LName, Sponsor_FName, Sponsor_EmailAddr, Sponsor_PhoneNo) " +
                                        $"VALUES('{Capitalize(lastName)}', '{Capitalize(firstName)}', '{emailAddr.ToLower()}', " +
                                        $"'{phoneNum}')";
                                        addRecord(sql);

                                        sql = $"SELECT Sponsor_ID FROM Sponsors WHERE Sponsor_LName = '{Capitalize(lastName)}' AND Sponsor_FName = '{Capitalize(firstName)}'";
                                        fk1 = getForeignKey(sql);
                                    }

                                    sql = "INSERT INTO Donations(Sponsor_ID, Donation_Date, Donation_Amount) " +
                                        $"VALUES({fk1}, '{date}', {nudReceiveAmount.Value})";
                                    addRecord(sql);

                                    sql = $"SELECT Donation_ID FROM Donations WHERE Sponsor_ID = {fk1} AND Donation_Amount = {nudReceiveAmount.Value}";
                                    fk1 = getForeignKey(sql);
                                    sql = $"SELECT DonationT_ID FROM Donation_Types WHERE Description = '{cbReceiveDescription.Text}'";
                                    fk2 = getForeignKey(sql);
                                    sql = "INSERT INTO Donation_Details VALUES(" +
                                        $"{fk1}, {fk2}, {nudReceiveAmount.Value})";
                                    addRecord(sql);

                                    string fullName = Capitalize(firstName) + " " + Capitalize(lastName);

                                    if (cbReceiveDescription.Text == "Money")
                                    {
                                        lstRecent.Items.Add(fullName + " donated " + nudReceiveAmount.Value.ToString("c") + " on " + date.ToLongDateString());
                                    }
                                    else
                                    {
                                        lstRecent.Items.Add(fullName + " donated " + nudReceiveAmount.Value + " " + cbReceiveDescription.Text + " on " + date.ToLongDateString());
                                    }

                                    MessageBox.Show("Donation data recorded successfully.");
                                }
                                else
                                {
                                    MessageBox.Show("Please enter the amount donated.");
                                    nudReceiveAmount.Focus();
                                }
                            }
                            else
                            {
                                MessageBox.Show("Please select donation description.");
                                cbReceiveDescription.Focus();
                            }
                        }
                        else
                        {
                            MessageBox.Show("Invalid phone number.Please enter a valid phone number.");
                            txtSponsorPhoneNumber.Focus();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Invalid email address. Please enter a valid email address.");
                        txtSponsorEmailAddress.Focus();
                    }
                }
                else
                {
                    MessageBox.Show("Please enter the correct sponsor's first name. Only letters are allowed.");
                    txtSponsorFirstName.Focus();
                }
            }
            else
            {
                MessageBox.Show("Please enter the correct sponsor's last name. Only letters are allowed.");
                txtSponsorLastName.Focus();
            }
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            string order = "";
            string sql = "";
            lblFilter.Text = "from " + ((DateTime)dpStartDate.Value).ToShortDateString() + " to " +
                ((DateTime)dpEndDate.Value).ToShortDateString();
            lblFilter.Visible = true;

            if (radReportLastNameDesc.Checked)
            {
                order = "ORDER BY Child_LName DESC";
                lblOrder.Text = "order by last name descending";
            }
            else if (radReportLastNameAsc.Checked)
            {
                order = "ORDER BY Child_LName ASC";
                lblOrder.Text = "order by last name ascending";
            }
            else if (radReportFirstNameDesc.Checked)
            {
                order = "ORDER BY Child_FName DESC";
                lblOrder.Text = "order by first name descending";
            }
            else if (radReportFirstNameAsc.Checked)
            {
                order = "ORDER BY Child_FName ASC";
                lblOrder.Text = "order by first name ascending";
            }

            lblOrder.Visible = true;

            sql = $"SELECT * FROM Children WHERE Arrival_Date BETWEEN '{dpStartDate.Value}' " + 
                $"AND '{dpEndDate.Value}' {order}";

            displayChildrenReport(sql);

            MessageBox.Show("Report created successfully.");
        }

        private void cbReports_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbReports.SelectedItem.ToString() == "Children Report")
            {
                ChildrenReportForm form = new ChildrenReportForm();
                form.ShowDialog();
            }
            else if (cbReports.SelectedItem.ToString() == "Donation Details Report")
            {
                DonationDetailReportForm form = new DonationDetailReportForm();
                form.ShowDialog();
            }
            else if (cbReports.SelectedItem.ToString() == "Donation Types Report")
            {
                DonationTypeReportForm form = new DonationTypeReportForm();
                form.ShowDialog();
            }
            else if (cbReports.SelectedItem.ToString() == "Donations Report")
            {
                DonationReportForm form = new DonationReportForm();
                form.ShowDialog();
            }
            else if (cbReports.SelectedItem.ToString() == "Sponsors Report")
            {
                SponsorReportForm form = new SponsorReportForm();
                form.ShowDialog();
            }
        }

        private void lstReport_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
