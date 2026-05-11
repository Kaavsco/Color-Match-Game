namespace ColorMatchGame
{
    partial class GameForm
    {
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up resources.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblColorText = new System.Windows.Forms.Label();
            this.btnYes = new System.Windows.Forms.Button();
            this.btnNo = new System.Windows.Forms.Button();
            this.panelBottom = new System.Windows.Forms.Panel();
            this.lblAvgReaction = new System.Windows.Forms.Label();
            this.lblScore = new System.Windows.Forms.Label();
            this.lblRound = new System.Windows.Forms.Label();
            this.gameTimer = new System.Windows.Forms.Timer(this.components);
            this.panelBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblColorText
            // 
            this.lblColorText.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold);
            this.lblColorText.ForeColor = System.Drawing.Color.Black;
            this.lblColorText.Location = new System.Drawing.Point(20, 30);
            this.lblColorText.Name = "lblColorText";
            this.lblColorText.Size = new System.Drawing.Size(560, 120);
            this.lblColorText.TabIndex = 0;
            this.lblColorText.Text = "RED";
            this.lblColorText.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnYes
            // 
            this.btnYes.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnYes.Location = new System.Drawing.Point(80, 180);
            this.btnYes.Name = "btnYes";
            this.btnYes.Size = new System.Drawing.Size(170, 64);
            this.btnYes.TabIndex = 1;
            this.btnYes.Text = "YES";
            this.btnYes.UseVisualStyleBackColor = true;
            this.btnYes.Click += new System.EventHandler(this.btnYes_Click);
            // 
            // btnNo
            // 
            this.btnNo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnNo.Location = new System.Drawing.Point(320, 180);
            this.btnNo.Name = "btnNo";
            this.btnNo.Size = new System.Drawing.Size(170, 64);
            this.btnNo.TabIndex = 2;
            this.btnNo.Text = "NO";
            this.btnNo.UseVisualStyleBackColor = true;
            this.btnNo.Click += new System.EventHandler(this.btnNo_Click);
            // 
            // panelBottom
            // 
            this.panelBottom.BackColor = System.Drawing.Color.MistyRose;
            this.panelBottom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelBottom.Controls.Add(this.lblAvgReaction);
            this.panelBottom.Controls.Add(this.lblScore);
            this.panelBottom.Controls.Add(this.lblRound);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(0, 270);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new System.Drawing.Size(600, 70);
            this.panelBottom.TabIndex = 3;
            // 
            // lblAvgReaction
            // 
            this.lblAvgReaction.AutoSize = true;
            this.lblAvgReaction.BackColor = System.Drawing.Color.LightPink;
            this.lblAvgReaction.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblAvgReaction.ForeColor = System.Drawing.Color.MistyRose;
            this.lblAvgReaction.Location = new System.Drawing.Point(365, 18);
            this.lblAvgReaction.Name = "lblAvgReaction";
            this.lblAvgReaction.Size = new System.Drawing.Size(205, 28);
            this.lblAvgReaction.TabIndex = 2;
            this.lblAvgReaction.Text = "Avg Reaction: 0.00 s";
            // 
            // lblScore
            // 
            this.lblScore.AutoSize = true;
            this.lblScore.BackColor = System.Drawing.Color.LightPink;
            this.lblScore.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblScore.ForeColor = System.Drawing.Color.MistyRose;
            this.lblScore.Location = new System.Drawing.Point(20, 18);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(87, 28);
            this.lblScore.TabIndex = 0;
            this.lblScore.Text = "Score: 0";
            // 
            // lblRound
            // 
            this.lblRound.AutoSize = true;
            this.lblRound.BackColor = System.Drawing.Color.LightPink;
            this.lblRound.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblRound.ForeColor = System.Drawing.Color.MistyRose;
            this.lblRound.Location = new System.Drawing.Point(180, 18);
            this.lblRound.Name = "lblRound";
            this.lblRound.Size = new System.Drawing.Size(129, 28);
            this.lblRound.TabIndex = 1;
            this.lblRound.Text = "Round: 1/20";
            // 
            // gameTimer
            // 
            this.gameTimer.Interval = 1110;
            this.gameTimer.Tick += new System.EventHandler(this.gameTimer_Tick);
            // 
            // GameForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(600, 340);
            this.Controls.Add(this.panelBottom);
            this.Controls.Add(this.btnNo);
            this.Controls.Add(this.btnYes);
            this.Controls.Add(this.lblColorText);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "GameForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Color Match - Play";
            this.Load += new System.EventHandler(this.GameForm_Load);
            this.panelBottom.ResumeLayout(false);
            this.panelBottom.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Label lblColorText;
        private System.Windows.Forms.Button btnYes;
        private System.Windows.Forms.Button btnNo;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Label lblAvgReaction;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblRound;
        private System.Windows.Forms.Timer gameTimer;
    }
}
