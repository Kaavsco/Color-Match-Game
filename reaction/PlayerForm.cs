using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ColorMatchGame
{
    public partial class PlayerForm : Form
    {
        string conStr = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=ColorMatchGameDB;Integrated Security=True";

        int selectedPlayerID = 0;

        public PlayerForm()
        {
            InitializeComponent();
        }

        private void PlayerForm_Load(object sender, EventArgs e)
        {
            LoadPlayers();
        }

        private void LoadPlayers()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Players", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvPlayers.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtName.Text.Trim() == "")
            {
                MessageBox.Show("Enter player name!");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    con.Open();
                    string query = "INSERT INTO Players (PlayerName, Age, Email) VALUES (@Name, @Age, @Email)";
                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@Name", txtName.Text);
                    cmd.Parameters.AddWithValue("@Age", txtAge.Text == "" ? (object)DBNull.Value : int.Parse(txtAge.Text));
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Player added!");
                LoadPlayers();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding player:\n" + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedPlayerID == 0)
            {
                MessageBox.Show("Select a player!");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    con.Open();
                    string query = "UPDATE Players SET PlayerName=@Name, Age=@Age, Email=@Email WHERE PlayerID=@ID";
                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@Name", txtName.Text);
                    cmd.Parameters.AddWithValue("@Age", txtAge.Text == "" ? (object)DBNull.Value : int.Parse(txtAge.Text));
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@ID", selectedPlayerID);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Player updated!");
                LoadPlayers();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating player:\n" + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedPlayerID == 0)
            {
                MessageBox.Show("Select a player!");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    con.Open();
                    string query = "DELETE FROM Players WHERE PlayerID=@ID";
                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@ID", selectedPlayerID);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Player deleted!");
                LoadPlayers();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting player:\n" + ex.Message);
            }
        }

        private void dgvPlayers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedPlayerID = int.Parse(dgvPlayers.Rows[e.RowIndex].Cells["PlayerID"].Value.ToString());
                txtName.Text = dgvPlayers.Rows[e.RowIndex].Cells["PlayerName"].Value.ToString();
                txtAge.Text = dgvPlayers.Rows[e.RowIndex].Cells["Age"].Value.ToString();
                txtEmail.Text = dgvPlayers.Rows[e.RowIndex].Cells["Email"].Value.ToString();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        void ClearFields()
        {
            selectedPlayerID = 0;
            txtName.Clear();
            txtAge.Clear();
            txtEmail.Clear();
        }

        private void dgvPlayers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
