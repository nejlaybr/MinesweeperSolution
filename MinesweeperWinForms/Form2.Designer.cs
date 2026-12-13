namespace MinesweeperWinForms
{
    partial class Form2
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
            tlpGameBoard = new TableLayoutPanel();
            label1 = new Label();
            lblBombsRemainig = new Label();
            btnNewGame = new Button();
            lblScore = new Label();
            lblTimer = new Label();
            SuspendLayout();
            // 
            // tlpGameBoard
            // 
            tlpGameBoard.Anchor = AnchorStyles.None;
            tlpGameBoard.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            tlpGameBoard.ColumnCount = 5;
            tlpGameBoard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpGameBoard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpGameBoard.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tlpGameBoard.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tlpGameBoard.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tlpGameBoard.ForeColor = Color.LightGray;
            tlpGameBoard.Location = new Point(259, 155);
            tlpGameBoard.Name = "tlpGameBoard";
            tlpGameBoard.RowCount = 5;
            tlpGameBoard.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpGameBoard.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpGameBoard.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tlpGameBoard.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tlpGameBoard.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tlpGameBoard.Size = new Size(776, 576);
            tlpGameBoard.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label1.Location = new Point(368, 734);
            label1.Name = "label1";
            label1.Size = new Size(366, 51);
            label1.TabIndex = 1;
            label1.Text = "Find all the bombs!";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblBombsRemainig
            // 
            lblBombsRemainig.AutoSize = true;
            lblBombsRemainig.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblBombsRemainig.Location = new Point(406, 64);
            lblBombsRemainig.Name = "lblBombsRemainig";
            lblBombsRemainig.Size = new Size(328, 45);
            lblBombsRemainig.TabIndex = 2;
            lblBombsRemainig.Text = "Bombs Remaining: 0";
            lblBombsRemainig.Click += lblBombsRemainig_Click;
            // 
            // btnNewGame
            // 
            btnNewGame.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnNewGame.Location = new Point(113, 48);
            btnNewGame.Name = "btnNewGame";
            btnNewGame.Size = new Size(150, 46);
            btnNewGame.TabIndex = 3;
            btnNewGame.Text = "New Game";
            btnNewGame.UseVisualStyleBackColor = true;
            btnNewGame.Click += btnNewGame_Click;
            // 
            // lblScore
            // 
            lblScore.AutoSize = true;
            lblScore.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblScore.Location = new Point(441, 847);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(118, 37);
            lblScore.TabIndex = 4;
            lblScore.Text = "Score: 0";
            // 
            // lblTimer
            // 
            lblTimer.AutoSize = true;
            lblTimer.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTimer.Location = new Point(629, 847);
            lblTimer.Name = "lblTimer";
            lblTimer.Size = new Size(220, 37);
            lblTimer.TabIndex = 5;
            lblTimer.Text = "Time: 0 seconds";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1496, 1138);
            Controls.Add(lblTimer);
            Controls.Add(lblScore);
            Controls.Add(btnNewGame);
            Controls.Add(lblBombsRemainig);
            Controls.Add(label1);
            Controls.Add(tlpGameBoard);
            Name = "Form2";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Minesweeper Game";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel tlpGameBoard;
        private Label label1;
        private Label lblBombsRemainig;
        private Button btnNewGame;
        private Label lblScore;
        private Label lblTimer;
    }
}