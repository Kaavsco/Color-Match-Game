using System;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Windows.Forms;

namespace ColorMatchGame
{
    public partial class LeaderboardForm : Form
    {
        string conStr = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=ColorMatchGameDB;Integrated Security=True";

        public LeaderboardForm()
        {
            InitializeComponent();
        }

        private void LeaderboardForm_Load(object sender, EventArgs e)
        {
            LoadLeaderboard();
        }

        private void LoadLeaderboard()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = @"SELECT TOP 10
                 P.PlayerID AS [Player ID],
                 P.PlayerName AS [Player],
                 MAX(S.CorrectAnswers) AS [Correct Answers],
                 CAST(ROUND(MIN(S.ReactionTimeAvg), 2) AS DECIMAL(10,2)) AS [Best Reaction],
                 COUNT(*) AS [Games Played]
                 FROM Players P
                 INNER JOIN Scores S ON P.PlayerID = S.PlayerID
                 GROUP BY P.PlayerID, P.PlayerName
                 ORDER BY 
                 MAX(S.CorrectAnswers) DESC,   
                 MIN(S.ReactionTimeAvg) ASC,   
                 COUNT(*) DESC;";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvLeaderboard.DataSource = dt;
            }
        }

    }
}
