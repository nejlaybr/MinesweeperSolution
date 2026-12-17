
/* 
 * Nejla Yber 
 * CST-250
 * Interactive Console Minesweeper
 * Milestone 5
 */

using MinesweeperLibrary.BusinessLogicLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Drawing.Text;
using System.Text;
using System.Windows.Forms;
using MinesweeperLibrary.Models;

namespace MinesweeperWinForms
{
    public partial class Form2 : Form
    {
        // Stores the Minesweeper board
        private Board? board;
        // Keeps game statistics while the application is running
        private static List<GameStat> gameStats = new List<GameStat>();
        // Stores the selected board size
        private int boardSize;
        // Stores the selected difficulty level
        private int difficulty;
        
        // Tracks the game time
        private System.Windows.Forms.Timer gameTimer = new System.Windows.Forms.Timer();
        // Counts the elapsed seconds
        private int elapsedSeconds = 0;
        // Default constructor
        public Form2()
        {
            InitializeComponent();
        }
        // Constructor that receives the board size 
        // and difficulty from Form1
        public Form2(int size, int selectedDifficulty)
        {
            InitializeComponent();
            // Sets the timer interval to one second
            gameTimer.Interval = 1000;
            // Connects the timer to its Tick event
            gameTimer.Tick += GameTimer_Tick;
            // Saves the values received from the Form1
            boardSize = size;
            difficulty = selectedDifficulty;
            // Creates the Minesweeper board
            board = new Board(boardSize);
            // Sets the difficulty
            board.Model.Difficulty = difficulty;
            // Plase bombs and counts nearby bombs
            board.SetupBombs();
            board.CountBombsNearby();
            // Places the special reward
            board.SetupSpecialReward();
            // Creates the buttons for the game board
            CreateGameBoard();
            UpdateGameBoard();
            // Reset the timer for a new game
            elapsedSeconds = 0;
            lblTimer.Text = "Time: 0 seconds";
            // Start the timer
            gameTimer.Start();
        }
        // Creates the buttons for the Minesweeper game board
        private void CreateGameBoard()

        {
            // Stops if the board has not beed created
            if (board == null)
            {
                return;
            }
            // Removes any buttons already on the board
            tlpGameBoard.Controls.Clear();
            // Set the number of rows and colums
            tlpGameBoard.RowCount = boardSize;
            tlpGameBoard.ColumnCount = boardSize;
            // Clears the old row and column sizes
            tlpGameBoard.RowStyles.Clear();
            tlpGameBoard.ColumnStyles.Clear();
            // Gives every row and column equal space
            for (int i = 0; i < boardSize; i++)
            {
                tlpGameBoard.RowStyles.Add(
                    new RowStyle(SizeType.Percent, 100f / boardSize));
                tlpGameBoard.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, 100f / boardSize));
            }
            // Creates one button for every cell
            for (int row = 0; row < boardSize; row++)
            {
                for (int col = 0; col < boardSize; col++)
                {
                    // Creates a new button
                    Button cellButton = new Button();
                    // Adds visible borders around each cell
                    cellButton.FlatStyle = FlatStyle.Flat;
                    cellButton.FlatAppearance.BorderSize = 1;
                    cellButton.FlatAppearance.BorderColor = Color.Black;


                    // Makes the button fill its cell
                    cellButton.Margin = new Padding(0);
                    // Makes the button fill the entire cell
                    cellButton.Dock = DockStyle.Fill;
                    // Stores teh cell's row and column
                    cellButton.Tag = new Point(row, col);
                    // Sets the button's appearance
                    cellButton.Text = "";
                    cellButton.BackColor = Color.LightGray;
                    cellButton.AutoSize = false;
                    cellButton.TextAlign = ContentAlignment.MiddleCenter;
                    cellButton.Padding = Padding.Empty;
                    int fontSize = boardSize >= 15 ? 12 :
                        boardSize >= 10 ? 14 : 16;

                    cellButton.Font = new Font("Arial", fontSize, FontStyle.Bold);
                    // Runs the CellButton_Click method when the player clicks a cell
                    cellButton.Click += CellButton_Click;
                    // Handles right-clicks to place or remove flags
                    cellButton.MouseUp += CellButton_MouseUp;
                    // Adds the button to the game board
                    tlpGameBoard.Controls.Add(cellButton, col, row);
                }
            }
        }
        // Handles click on the Minesweeper button
        private void CellButton_Click(object? sender, EventArgs e)
        {
            // Check whether the board exist
            if (board == null)
            {
                return;
            }
            // Checks whether the cliked control is a button
            if (sender is not Button CellButton)
            {
                return;
            }
            // Gets the row and column from the button
            Point position = (Point)CellButton.Tag;
            // Reveals the selected cell on teh game board
            board.VisitCell(position.X, position.Y);
            // Updates teh buttons after teh cell is revealed
            UpdateGameBoard();

            // Checks wether the player lost
            if (board.Model.GameState == GameState.Lost)
            {
                label1.Text = "Game Over! You Lost!";
                gameTimer.Stop();
            }
            // Checks whether the player won
            else if (board.Model.GameState == GameState.Won)
            {
                // Stops the timer when the player wins.
                gameTimer.Stop();
                // Calculates how many seconds the game took.
                double timeTaken = (board.Model.EndTime - board.Model.StartTime).TotalSeconds;

                // Subtracts points based on the time taken.
                int timePenalty = (int)timeTaken;

                // Calculates the final score.
                int score = Math.Max(0, (boardSize * difficulty * 100) - timePenalty);

                // Displays the final score.
                lblScore.Text = "Score: " + score;

                label1.Text = "Congratulations! You Won!";
                // Opens Form3 to collect the winner's name 
                using (Form3 winnerForm = new Form3())
                {
                    if (winnerForm.ShowDialog() == DialogResult.OK)
                    {
                        // Creates a game statistics record
                        GameStat gameStat = new GameStat
                        {
                            Id = gameStats.Count + 1, Name = winnerForm.WinnerName, Score = score, GameTime = DateTime.Now
                        };
                        // Adds the winners information to the statistics list
                        gameStats.Add(gameStat);

                        // Opens the high scores window
                        using (Form4 highScoresFrom = new Form4(gameStats))
                        {
                            highScoresFrom.ShowDialog();
                        }
                    }
                }
            }
        }
        // Updates the burrons to show the current board information
        private void UpdateGameBoard()
        {
            // D=Stops if the board has not been created 
            if (board == null)
            {
                return;
            }
            // Checks every button on the game board
            foreach (Control control in tlpGameBoard.Controls)
            {
                // Makes sure the control is a button
                if (control is not Button cellButton)
                {
                    continue;
                }
                // Gets the row and colum from the button
                Point position = (Point)cellButton.Tag;
                //Gets the matching cell from the board
                var cell = board.Model.Cells[position.X, position.Y];
                // Displays a flag if the cell is flagged
                if (cell.IsFlagged)
                {
                    cellButton.Text = "F";
                    cellButton.BackColor = Color.LightYellow;
                }
                // Displays information only if the cell was visited
                else if (cell.IsVisited)
                {
                    cellButton.BackColor = Color.White;
                    // Diplays a bomb
                    if (cell.IsBomb)
                    {
                        cellButton.Text = "*";
                        cellButton.BackColor = Color.Red;
                    }
                    // Displays the special reward
                    else if (cell.HasSpecialReward)
                    {
                        cellButton.Text = "$";
                        cellButton.BackColor = Color.LightGreen;
                        cellButton.UseVisualStyleBackColor = false;
                    }
                    // Displays the number of nearby bombs
                    else if (cell.NumberOfBombNeighbors > 0)
                    {
                        cellButton.Text = cell.NumberOfBombNeighbors.ToString();
                        cellButton.ForeColor = Color.Blue;
                    }
                    // Leaves an empty cell blank
                    else
                    {
                        cellButton.Text = "";
                    }
                }
                // Counts the total bombs and flags
                int totalBombs = 0;
                int flagsPlaced = 0;
                foreach (CellModel bombCell in board.Model.Cells)
                {
                    if (bombCell.IsBomb)
                    {
                        totalBombs++;
                    }

                    if (bombCell.IsFlagged)
                    {
                        flagsPlaced++;

                    }
                }
                // Updates the remaining bomb count.
                int bombsRemaining = Math.Max(0, totalBombs - flagsPlaced);
                lblBombsRemainig.Text = "Bombs Remaining: " + bombsRemaining;
            }
        }
        // Handler right-clicks on game board cells
        private void CellButton_MouseUp(object? sender, MouseEventArgs e)
        {

            // Only responds to the right mouse button
            if (e.Button != MouseButtons.Right)
            {
                return;
            }
            // Check whether the board exists
            if (board == null)
            {
                return;
            }
            // Checks whether the cliked control is a button
            if (sender is not Button cellButton)
            {
                return;
            }
            // Gets the row and column of teh clicked cell
            Point Position = (Point)cellButton.Tag;
            // Places or removes a flag
            board.FlagCell(Position.X, Position.Y);
            // Updates the buttons
            UpdateGameBoard();
            // Checks whether the palyer won
            if (board.Model.GameState == GameState.Won)
            {
                // Stops the timer
                gameTimer.Stop();
                // Calculates the time taken
                double timeTaken = (board.Model.EndTime - board.Model.StartTime).TotalSeconds;
                // Subtracts points based on the time taken
                int timePenalty = (int)timeTaken;
                // Calculates the final score
                int score = Math.Max(0, (boardSize * difficulty * 100) - timePenalty);
                // Dislays the final score
                lblScore.Text = "Score: " + score;
                label1.Text = "Congratulations! You Won!";
                // Opens Form3 to collect the winner's name.
                using (Form3 winnerForm = new Form3())
                {
                    if (winnerForm.ShowDialog() == DialogResult.OK)
                    {
                        // Creates a game statistics record.
                        GameStat gameStat = new GameStat
                        {
                            Id = gameStats.Count + 1,
                            Name = winnerForm.WinnerName,
                            Score = score,
                            GameTime = DateTime.Now
                        };

                        // Adds the winner's information to the statistics list.
                        gameStats.Add(gameStat);

                        // Opens the high scores window.
                        using (Form4 highScoresForm = new Form4(gameStats))
                        {
                            highScoresForm.ShowDialog();
                        }
                    }
                }
            }
        }
        private void btnNewGame_Click(object sender, EventArgs e)
        {
            gameTimer.Stop();
            Form1? startForm = Application.OpenForms
                .OfType<Form1>()
                .FirstOrDefault();
            if (startForm != null)
            {
                startForm.Show();
                startForm.Activate();
            }
            this.Close();
        }
        private void lblBombsRemainig_Click(object sender, EventArgs e)
        {

        }
        // Update the timer every second
        private void GameTimer_Tick(object? sender, EventArgs e)
        {
            // Add one second to the elapsed time
            elapsedSeconds++;
            // Dispaly the elapsed time
            lblTimer.Text = "Time: " + elapsedSeconds + " seconds";
        }
    }
}
 


