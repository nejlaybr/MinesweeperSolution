/*
 * Nejla Yber
 * CST-250
 * Interactive Console Minesweeper
 * Milestone 3
 */

namespace MinesweeperLibrary.BusinessLogicLayer
{
    // This abstract class defines the basic actions for a game board.
    public abstract class GameBoard
    {
        // Sets up the bombs on the board.
        public abstract void SetupBombs();

        // Counts the bombs around each cell.
        public abstract void CountBombsNearby();
    }
}