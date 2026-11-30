/*
 * Nejla Yber
 * CST-250
 * Interactive Console Minesweeper
 * Milestone 2
 */

using System;

namespace MinesweeperLibrary.Models
{
    // Stores the information for the entire game board.
    public class BoardModel
    {
        // Stores the size of the board.
        public int Size { get; set; }

        // Stores when the game started.
        public DateTime StartTime { get; set; }

        // Stores when the game ended.
        public DateTime EndTime { get; set; }

        // Stores all cells on the board.
        public CellModel[,] Cells { get; set; } = new CellModel[0, 0];

        // Stores the selected difficulty level.
        public int Difficulty { get; set; } = 1;

        // Stores the number of special rewards collected.
        public int RewardsRemaining { get; set; } = 0;

        // Stores the current game state.
        public GameState GameState { get; set; } = GameState.InProgress;
    }
}