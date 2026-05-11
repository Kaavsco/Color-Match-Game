using System;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace ColorMatchGame
{
    public partial class GameForm : Form
    {
        
        string conStr = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=ColorMatchGameDB;Integrated Security=True";

        int playerID;
        int round = 1;
        int totalRounds = 20;         
        int score = 0;
        int correctCount = 0;
        double totalReactionTime = 0.0;

        Random rand = new Random();
        Stopwatch stopwatch = new Stopwatch();

        
        string[] colors = { "RED", "BLUE", "GREEN", "YELLOW" };
        Color[] bgColors = { Color.Red, Color.Blue, Color.Green, Color.Yellow };

        int currentTextIndex = 0;
        int currentBgIndex = 0;

        public GameForm(int pid)
        {
            InitializeComponent();
            playerID = pid;
        }

        private void GameForm_Load(object sender, EventArgs e)
        {
           
            lblScore.Text = "Score: 0";
            lblRound.Text = $"Round: {round}/{totalRounds}";
            lblAvgReaction.Text = "Avg Reaction: 0.00 s";

            
            StartNewRound();
            gameTimer.Start();
        }

        private void StartNewRound()
        {
            
            stopwatch.Restart();

          
            currentTextIndex = rand.Next(colors.Length);
            currentBgIndex = rand.Next(bgColors.Length);

            lblColorText.Text = colors[currentTextIndex];

            
            this.BackColor = bgColors[currentBgIndex];

            
            lblRound.Text = $"Round: {round}/{totalRounds}";

           
            btnYes.Enabled = true;
            btnNo.Enabled = true;
        }

        
        private bool IsMatch()
        {
            return currentTextIndex == currentBgIndex;
        }

        
        private void gameTimer_Tick(object sender, EventArgs e)
        {
            
            btnYes.Enabled = false;
            btnNo.Enabled = false;

            RoundFinish(false);
        }

        private void btnYes_Click(object sender, EventArgs e)
        {
            
            btnYes.Enabled = false;
            btnNo.Enabled = false;

            RoundFinish(IsMatch());
        }

        private void btnNo_Click(object sender, EventArgs e)
        {
            btnYes.Enabled = false;
            btnNo.Enabled = false;

            RoundFinish(!IsMatch());
        }

        private void RoundFinish(bool correct)
        {
            
            stopwatch.Stop();
            double thisReaction = stopwatch.Elapsed.TotalSeconds;
            totalReactionTime += thisReaction;

            if (correct)
            {
                score++;
                correctCount++;
            }

           
            lblScore.Text = "Score: " + score;

           
            double avgReactionSoFar = totalReactionTime / (double)round;
            lblAvgReaction.Text = $"Avg Reaction: {Math.Round(avgReactionSoFar, 2):F2} s";

            
            round++;
            if (round > totalRounds)
            {
                EndGame();
                return;
            }

            
            gameTimer.Stop();
            StartNewRound();
            gameTimer.Start();
        }

        private void EndGame()
        {
            gameTimer.Stop();

            double finalAvg = totalReactionTime / (double)totalRounds;
            finalAvg = Math.Round(finalAvg, 2);
            
            try
            {
                SaveResultToDB(finalAvg);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving result: " + ex.Message);
            }

           
            MessageBox.Show($"Game Over!\nScore: {score}\nCorrect: {correctCount}\nAvg Reaction: {finalAvg:F2} s", "Result");

            this.Close();
        }

        private void SaveResultToDB(double avg)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();
                string query = @"INSERT INTO Scores (PlayerID, Score, CorrectAnswers, ReactionTimeAvg)
                                 VALUES (@pid, @s, @c, @avg)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@pid", playerID);
                    cmd.Parameters.AddWithValue("@s", score);
                    cmd.Parameters.AddWithValue("@c", correctCount);
                    cmd.Parameters.AddWithValue("@avg", avg);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
