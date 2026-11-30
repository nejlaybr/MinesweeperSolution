
/*
 * Nejla Yber
 * CST-250
 * Interactive Console Minesweeper
 * Milestone 2
 */

namespace MinesweeperLibrary.Models
{
    // Represents the current state of the Minesweeper game.
    public enum GameState
    {
        // The player is still playing.
        InProgress,

        // The player has won the game.
        Won,

        // The player has lost the game.
        Lost
    }
}