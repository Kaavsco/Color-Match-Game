using System;
using System.Windows.Forms;

namespace ColorMatchGame
{
    public partial class MainMenuForm : Form
    {
        public MainMenuForm()
        {
            InitializeComponent();
        }

        private void btnStartGame_Click(object sender, EventArgs e)
        {
            using (SelectPlayerForm sp = new SelectPlayerForm())
            {
                if (sp.ShowDialog() == DialogResult.OK)
                {
                    int pid = sp.SelectedPlayerID;
                    using (GameForm gf = new GameForm(pid))
                    {
                        gf.ShowDialog();
                    }
                }
            }
        }

        private void btnPlayers_Click(object sender, EventArgs e)
        {
            using (PlayerForm pf = new PlayerForm())
            {
                pf.ShowDialog();
            }
        }

        private void btnLeaderboard_Click(object sender, EventArgs e)
        {
            using (LeaderboardForm lf = new LeaderboardForm())
            {
                lf.ShowDialog();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
