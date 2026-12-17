
/* Nejla Yber 
 * CST-250
 * Interactive Console Minesweeper
 * Milestone 5
 * Description: This form display and manages game statistics
 */

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Text.Json;
using System.Linq;
using MinesweeperLibrary.Models;
using System.Drawing.Text;

namespace MinesweeperWinForms
{
    public partial class Form4 : Form
    {
        // Stores the game statistic
        private List<GameStat> gameStats = new List<GameStat>();
        // Creates the high score form
        public Form4()
        {
            InitializeComponent();
            DisplayHighScores();
        }
        // Receives game statistics form Form2
        public Form4(List<GameStat> statistics)
        {
            InitializeComponent();
            gameStats = statistics ?? new List<GameStat>();
            DisplayHighScores();
        }
        // Displays the game statistics in the DataGridView
        private void DisplayHighScores()
        {
            dgvHighScores.AutoGenerateColumns = true;
            dgvHighScores.DataSource = null;
            dgvHighScores.DataSource = gameStats;
        }
        // Saves the high scores to a JSON file
        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "JSON Files (*.json)|*.json";
                saveDialog.FileName = "HighScores.json";
                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    string json = JsonSerializer.Serialize(gameStats, new JsonSerializerOptions { WriteIndented = true });
                    File.WriteAllText(saveDialog.FileName, json);
                    MessageBox.Show("High scores saved sucessfully.");
                }
            }
        }
        // Loads high scores from a JSON file
        private void loadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openDialog = new OpenFileDialog())
            {
                openDialog.Filter = "JSON Files (*.json)|*.json";
                if (openDialog.ShowDialog() == DialogResult.OK)
                {
                    string json = File.ReadAllText(openDialog.FileName);
                    gameStats = JsonSerializer.Deserialize<List<GameStat>>(json) ?? new List<GameStat>();
                    DisplayHighScores();
                }
            }
        }
        // Stores the scores from highest to lowest
        private void byScoreToolStripMenuItem_Click(object sender, EventArgs e)

        {
            gameStats = gameStats.OrderByDescending(stat => stat.Score).ToList();
            DisplayHighScores();

        }
        // Sorts the players alpbetically by name
        private void byNameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            gameStats = gameStats.OrderBy(stat => stat.Name).ToList();
            DisplayHighScores();
        }
        // Sorts the scores by the game date
        private void byDateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            gameStats = gameStats.OrderByDescending(stat => stat.GameTime).ToList();
            DisplayHighScores();
        }
        // Exits the application

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        // Closes the scores window
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void eNTERToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
        // Handles the File menu click event.
        private void fileToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
        }
        // Sorts the players alphabetically by name
        private void byNameToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            gameStats = gameStats.OrderBy(stat => stat.Name).ToList();
            DisplayHighScores();
        }
        // Sorts players by scores from hihest to lowest
        private void byScoreToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            gameStats = gameStats.OrderByDescending(stat => stat.Score).ToList();
            // Refreshes the DataGridView
            DisplayHighScores();

        }
        // Sorts games by date, showing the newest game first
        private void byToolStripMenuItem_Click(object sender, EventArgs e)
        {
            gameStats = gameStats.OrderByDescending(stat => stat.GameTime).ToList();
            DisplayHighScores();
        }

        private void loadToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            // Loads high scores from a JSON file.
            using (OpenFileDialog openDialog = new OpenFileDialog())
            {
                openDialog.Filter = "JSON Files (*.json)|*.json";

                if (openDialog.ShowDialog() == DialogResult.OK)
                {
                    string json = File.ReadAllText(openDialog.FileName);

                    gameStats = JsonSerializer.Deserialize<List<GameStat>>(json)
                                ?? new List<GameStat>();

                    DisplayHighScores();

                    MessageBox.Show("High scores loaded successfully.");
                }
            }
        }
        // Exit the Minesweeper application
        private void exitToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}


  