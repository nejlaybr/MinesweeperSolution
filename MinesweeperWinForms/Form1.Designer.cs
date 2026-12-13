namespace MinesweeperWinForms
{
    partial class Form1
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
            lblTitle = new Label();
            lblDifficulty = new Label();
            cmbDifficulty = new ComboBox();
            btnStartGame = new Button();
            lblBoardSize = new Label();
            nudBoardSize = new NumericUpDown();
            lblInstructions = new Label();
            ((System.ComponentModel.ISupportInitialize)nudBoardSize).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.Location = new Point(289, 86);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(410, 72);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "MINESWEEPER";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDifficulty
            // 
            lblDifficulty.AutoSize = true;
            lblDifficulty.Location = new Point(316, 514);
            lblDifficulty.Name = "lblDifficulty";
            lblDifficulty.Size = new Size(186, 32);
            lblDifficulty.TabIndex = 1;
            lblDifficulty.Text = "Select Difficulty:";
            // 
            // cmbDifficulty
            // 
            cmbDifficulty.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDifficulty.FormattingEnabled = true;
            cmbDifficulty.Items.AddRange(new object[] { "Easy ", "Medium", "Hard" });
            cmbDifficulty.Location = new Point(571, 506);
            cmbDifficulty.Name = "cmbDifficulty";
            cmbDifficulty.Size = new Size(242, 40);
            cmbDifficulty.TabIndex = 2;
            // 
            // btnStartGame
            // 
            btnStartGame.Location = new Point(289, 246);
            btnStartGame.Name = "btnStartGame";
            btnStartGame.Size = new Size(150, 46);
            btnStartGame.TabIndex = 3;
            btnStartGame.Text = "Start Game";
            btnStartGame.UseVisualStyleBackColor = true;
            btnStartGame.Click += btnStartGame_Click;
            // 
            // lblBoardSize
            // 
            lblBoardSize.AutoSize = true;
            lblBoardSize.Location = new Point(352, 380);
            lblBoardSize.Name = "lblBoardSize";
            lblBoardSize.Size = new Size(131, 32);
            lblBoardSize.TabIndex = 4;
            lblBoardSize.Text = "Board Size:";
            // 
            // nudBoardSize
            // 
            nudBoardSize.Location = new Point(571, 373);
            nudBoardSize.Maximum = new decimal(new int[] { 15, 0, 0, 0 });
            nudBoardSize.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            nudBoardSize.Name = "nudBoardSize";
            nudBoardSize.Size = new Size(240, 39);
            nudBoardSize.TabIndex = 5;
            nudBoardSize.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // lblInstructions
            // 
            lblInstructions.AutoSize = true;
            lblInstructions.Location = new Point(510, 253);
            lblInstructions.Name = "lblInstructions";
            lblInstructions.Size = new Size(619, 32);
            lblInstructions.TabIndex = 6;
            lblInstructions.Text = "Choose a difficulty and board size, then click Start Game.";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1581, 1191);
            Controls.Add(lblInstructions);
            Controls.Add(nudBoardSize);
            Controls.Add(lblBoardSize);
            Controls.Add(btnStartGame);
            Controls.Add(cmbDifficulty);
            Controls.Add(lblDifficulty);
            Controls.Add(lblTitle);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Minesweeper";
            ((System.ComponentModel.ISupportInitialize)nudBoardSize).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblDifficulty;
        private ComboBox cmbDifficulty;
        private Button btnStartGame;
        private Label lblBoardSize;
        private NumericUpDown nudBoardSize;
        private Label lblInstructions;
    }
}