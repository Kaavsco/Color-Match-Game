using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ColorMatchGame
{
    public partial class SelectPlayerForm : Form
    {
        
        string conStr = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=ColorMatchGameDB;Integrated Security=True";

        public int SelectedPlayerID { get; private set; }

        public SelectPlayerForm()
        {
            InitializeComponent();
        }

        private void SelectPlayerForm_Load(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT PlayerID, PlayerName FROM Players", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    comboPlayers.DataSource = dt;
                    comboPlayers.DisplayMember = "PlayerName";
                    comboPlayers.ValueMember = "PlayerID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading players:\n" + ex.Message);
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (comboPlayers.SelectedValue != null)
            {
                SelectedPlayerID = Convert.ToInt32(comboPlayers.SelectedValue);
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show("Please select a player.");
                this.DialogResult = DialogResult.None;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}
