
/*
 *  CST-250
 * Interactive Console Minesweeper
 * Milestone 5
 * Description: Stores the player's game statistic
 */

using System;

namespace MinesweeperLibrary.Models
{
    // Stores information about a completed game.
    public class GameStat
    {
        // Unique ID for each game record.
        public int Id { get; set; }

        // Name of the player.
        public string Name { get; set; } = string.Empty;

        // Player's final score.
        public int Score { get; set; }

        // Date and time when the game was completed.
        public DateTime GameTime { get; set; }


    }
}
