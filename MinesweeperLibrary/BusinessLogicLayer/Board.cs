/* 
 * Nejla Yber 
 * CST-250
 * Interactive Console Minesweeper
 * Milestone 4
 */

using System;
using MinesweeperLibrary.Models;

namespace MinesweeperLibrary.BusinessLogicLayer
{
    public class Board : GameBoard
    {
        // Stores the board information and all game cells.
        public BoardModel Model { get; private set; }

        // Creates the board and initializes every cell.
        public Board(int size)
        {
            // Check that the board size is valid.
            if (size <= 0)
            {
                throw new ArgumentException("Board size must be greater than zero.");
            }

            // Create the board model.
            Model = new BoardModel
            {
                Size = size,
                Cells = new CellModel[size, size],
                StartTime = DateTime.Now,
                GameState = GameState.InProgress
            };

            // Create each cell and set its row and column.
            for (int row = 0; row < size; row++)
            {
                for (int column = 0; column < size; column++)
                {
                    Model.Cells[row, column] = new CellModel
                    {
                        Row = row,
                        Column = column
                    };
                }
            }
        }

        // Randomly places bombs on the board based on difficulty.
        public override void SetupBombs()
        {
            Random random = new Random();

            // Resets all cells before starting a new game.
            foreach (CellModel cell in Model.Cells)
            {
                cell.IsBomb = false;
                cell.IsVisited = false;
                cell.IsFlagged = false;
                cell.HasSpecialReward = false;
                cell.NumberOfBombNeighbors = 0;
            }

            // Resets the game status and collected rewards.
            Model.RewardsRemaining = 0;
            Model.GameState = GameState.InProgress;
            Model.EndTime = default;

            int totalCells = Model.Size * Model.Size;

            // Sets the bomb percentage for each difficulty level.
            double bombPercentage = Model.Difficulty switch
            {
                1 => 0.1,
                2 => 0.2,
                3 => 0.3,
                _ => throw new ArgumentException("Invalid difficulty level.")
            };

            int bombCount = (int)(totalCells * bombPercentage);

            // Places bombs in random cells without duplicates.
            for (int i = 0; i < bombCount; i++)
            {
                int row;
                int column;

                do
                {
                    row = random.Next(Model.Size);
                    column = random.Next(Model.Size);
                }
                while (Model.Cells[row, column].IsBomb);

                Model.Cells[row, column].IsBomb = true;
            }
        }

        // Counts the bombs surrounding each cell.
        public override void CountBombsNearby()
        {
            for (int row = 0; row < Model.Size; row++)
            {
                for (int column = 0; column < Model.Size; column++)
                {
                    CellModel cell = Model.Cells[row, column];

                    // Gives bomb cells a value of 9.
                    if (cell.IsBomb)
                    {
                        cell.NumberOfBombNeighbors = 9;
                        continue;
                    }

                    int bombCount = 0;

                    // Checks all eight neighboring positions.
                    for (int r = row - 1; r <= row + 1; r++)
                    {
                        for (int c = column - 1; c <= column + 1; c++)
                        {
                            // Makes sure the neighboring position is inside the board.
                            if (r >= 0 && r < Model.Size &&
                                c >= 0 && c < Model.Size)
                            {
                                if (Model.Cells[r, c].IsBomb)
                                {
                                    bombCount++;
                                }
                            }
                        }
                    }

                    // Saves the number of nearby bombs.
                    cell.NumberOfBombNeighbors = bombCount;
                }
            }
        }
        // Randomly places one special reward on a cell without a bomb.
        public void SetupSpecialReward()
        {
            // Create a random number generator.
            Random random = new Random();

            int row;
            int column;

            // Keeps selecting cells until an empty cell is found.
            do
            {
                row = random.Next(Model.Size);
                column = random.Next(Model.Size);
            }
            while (Model.Cells[row, column].IsBomb);

            // Marks the selected cell as a special reward.
            Model.Cells[row, column].HasSpecialReward = true;


            //The player has no collected rewards at the start.
            Model.RewardsRemaining = 0;
        }
        // Reveals the selected cell and checks whether it contains a bomb.
        public bool VisitCell(int row, int column)
        {
            CheckCoordinates(row, column);

            CellModel cell = Model.Cells[row, column];

            // Prevents visiting a flagged or already visited cell.
            if (cell.IsVisited || cell.IsFlagged ||
                Model.GameState != GameState.InProgress)
            {
                return false;
            }

            cell.IsVisited = true;

            // Ends the game if the player visits a bomb.
            if (cell.IsBomb)
            {
                Model.GameState = GameState.Lost;
                Model.EndTime = DateTime.Now;
                return true;
            }

            // Gives the player one reward when visiting a reward cell.
            if (cell.HasSpecialReward)
            {
                Model.RewardsRemaining++;
                cell.HasSpecialReward = false;
            }
            // Uses recursion to reveal connected empty cells.
            if (cell.NumberOfBombNeighbors == 0)
            {
                FloodFill(row, column);
            }

            // Checks whether the player has won the game.
            DetermineGameState();

            return true;
        }

        // Recursively reveals connected empty cells.
        private void FloodFill(int row, int column)
        {
            // Checks all eight neighboring cells.
            for (int r = row - 1; r <= row + 1; r++)
            {
                for (int c = column - 1; c <= column + 1; c++)
                {
                    // Skips the current cell.
                    if (r == row && c == column)
                    {
                        continue;
                    }

                    // Makes sure the cell is inside the board.
                    if (r < 0 || r >= Model.Size ||
                        c < 0 || c >= Model.Size)
                    {
                        continue;
                    }

                    CellModel cell = Model.Cells[r, c];

                    // Skips bombs, flagged cells, and visited cells.
                    if (cell.IsBomb || cell.IsFlagged || cell.IsVisited)
                    {
                        continue;
                    }

                    // Reveals the neighboring cell.
                    cell.IsVisited = true;

                    // Collects a reward if the cell contains one.
                    if (cell.HasSpecialReward)
                    {
                        Model.RewardsRemaining++;
                        cell.HasSpecialReward = false;
                    }

                    // Continues recursively through empty cells.
                    if (cell.NumberOfBombNeighbors == 0)
                    {
                        FloodFill(r, c);
                    }
                }
            }
        }

        // Places a flag or removes an existing flag.
        public bool FlagCell(int row, int column)
        {
            CheckCoordinates(row, column);

            CellModel cell = Model.Cells[row, column];

            // Flags cannot be placed on visited cells or after the game ends.
            if (cell.IsVisited ||
                Model.GameState != GameState.InProgress)
            {
                return false;
            }
            // Places or removes the flag.
            cell.IsFlagged = !cell.IsFlagged;

            // Checks whether the player has won.
            DetermineGameState();

            return true;
        }
        // Checks whether the player has won, lost, or is still playing.
        public GameState DetermineGameState()
        {
            // A visited bomb means the player has lost.
            if (Model.GameState == GameState.Lost)
            {
                return GameState.Lost;
            }

            // Check every cell on the board.
            foreach (CellModel cell in Model.Cells)
            {
                // Check whether a bomb cell has been visited.
                if (cell.IsBomb && cell.IsVisited)
                {
                    Model.GameState = GameState.Lost;
                    Model.EndTime = DateTime.Now;
                    return Model.GameState;
                }

                // A safe cell must be visited.
                if (!cell.IsBomb && !cell.IsVisited)
                {
                    Model.GameState = GameState.InProgress;
                    return Model.GameState;
                }

                // A bomb must be correctly flagged.
                if (cell.IsBomb && !cell.IsFlagged)
                {
                    Model.GameState = GameState.InProgress;
                    return Model.GameState;
                }
            }
            // The player wins when all safe cells are visited
            // and all bomb cells are correctly flagged.
            Model.GameState = GameState.Won;
            Model.EndTime = DateTime.Now;

            return Model.GameState;
        }
        // Uses one collected reward to check whether a selected cell has a bomb.
        public bool UseSpecialBonus(int row, int column)
        {
            CheckCoordinates(row, column);

            // Checks whether the player has a reward available.
            if (Model.RewardsRemaining <= 0)
            {
                throw new InvalidOperationException(
                    "You do not have any rewards remaining.");
            }

            // Prevents using rewards after the game ends.
            if (Model.GameState != GameState.InProgress)
            {
                throw new InvalidOperationException(
                    "The game is already over.");
            }

            // Uses one reward and returns whether the selected cell is a bomb.
            Model.RewardsRemaining--;

            return Model.Cells[row, column].IsBomb;
        }

        // Checks whether the selected row and column are valid.
        private void CheckCoordinates(int row, int column)
        {
            if (row < 0 || row >= Model.Size ||
                column < 0 || column >= Model.Size)
            {
                throw new ArgumentOutOfRangeException(
                    "The selected cell is outside the board.");
            }
        }
    }
}
