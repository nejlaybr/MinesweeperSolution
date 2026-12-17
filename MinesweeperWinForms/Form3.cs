
/*
 * Nejla Yber
 * CST-250
 * Interactive Console Minesweeper
 * Milestone 5
 * Description: This form collects the winner's name.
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
    public partial class Form3 : Form
    {
        // Stoes the winner's name
        public string WinnerName { get; private set; } = string.Empty;
        public Form3()
        {
            InitializeComponent();
        }
        // Check that the player entered a name
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtWinnerName.Text))
            {
                MessageBox.Show("Please enter your name.");
                return;
            }
            // Saves the player's name
            WinnerName = txtWinnerName.Text.Trim();
            // Closes Form3 after the name is entered
            this.DialogResult = DialogResult.OK;
            this.Close();

        }
    }
}
