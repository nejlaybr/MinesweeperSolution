
/* Nejla yber 
 * CST-250
 * Interactive Console Minesweeper
 * Milestone 5
 */

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MinesweeperWinForms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnStartGame_Click(object sender, EventArgs e)
        {
            // Gets the boar size selected by the player
            int boardSize = (int)nudBoardSize.Value;
            // Converts the selected difficulty into a number
            // Easy = 1, Medium = 2, Hard = 3,
            int difficulty = cmbDifficulty.SelectedIndex + 1;
            if (cmbDifficulty.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a difficulty.");
                return;
            }
            // Creates the game window and passes teh board size 
            // and difficulty to Form2
            Form2 gameForm = new Form2(boardSize, difficulty);
            // Opens the Minesweeper game window
            gameForm.Show();
            // Hides the setup window
            this.Hide();
        }
    }
}
