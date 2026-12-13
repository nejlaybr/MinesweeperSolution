/* 
 * Nejla Yber 
 * CST-250
 * Interactive Console Minesweeper
 * Milestone 4 
 */

namespace MinesweeperLibrary.Models
{
    public class CellModel
    {
        // Stores the cell's position on the board.
        public int Row { get; set; } = -1;
        public int Column { get; set; } = -1;

        // Tracks whether the player has visited this cell.
        public bool IsVisited { get; set; } = false;

        // Tracks whether this cell contains a bomb.
        public bool IsBomb { get; set; } = false;

        // Tracks whether the player has placed a flag.
        public bool IsFlagged { get; set; } = false;

        // Stores the number of bombs in nearby cells.
        public int NumberOfBombNeighbors { get; set; } = 0;

        // Tracks whether this cell contains a special reward.
        public bool HasSpecialReward { get; set; } = false;
    }
}