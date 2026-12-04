
/*
 * Nejla Yber
 * CST-250
 * Interactive Console Minesweeper
 * Milestone 3
 */

using MinesweeperLibrary.BusinessLogicLayer;
using MinesweeperLibrary.Models;
using Xunit;

namespace MinesweeperTests
{
    public class UnitTest1
    {
        // Tests that the board is created with the correct size.
        [Fact]
        public void TestBoardInitialization()
        {
            int size = 5;
            Board board = new Board(size);

            Assert.Equal(size, board.Model.Size);
            Assert.Equal(size * size, board.Model.Cells.Length);
        }

        // Tests that bombs are placed based on the selected difficulty.
        [Fact]
        public void TestSetupBombs()
        {
            int size = 10;
            Board board = new Board(size);
            board.Model.Difficulty = 2;

            board.SetupBombs();

            int bombCount = 0;

            // Count the bombs on the board.
            for (int row = 0; row < size; row++)
            {
                for (int column = 0; column < size; column++)
                {
                    if (board.Model.Cells[row, column].IsBomb)
                    {
                        bombCount++;
                    }
                }
            }

            int expectedBombCount = (int)(size * size * 0.2);

            Assert.Equal(expectedBombCount, bombCount);
        }

        // Tests the number of bombs surrounding a cell.
        [Fact]
        public void TestCountBombsNearby()
        {
            // Arrange
            Board board = new Board(3);

            board.Model.Cells[0, 0].IsBomb = true;
            board.Model.Cells[0, 1].IsBomb = true;

            // Act
            board.CountBombsNearby();

            // Assert
            Assert.Equal(2,
                board.Model.Cells[1, 1].NumberOfBombNeighbors);
        }

        // Tests that visiting a safe cell marks it as visited.
        [Fact]
        public void TestVisitSafeCell()
        {
            Board board = new Board(2);

            board.Model.Cells[0, 0].IsBomb = true;

            bool result = board.VisitCell(0, 1);

            Assert.True(result);
            Assert.True(board.Model.Cells[0, 1].IsVisited);
            Assert.Equal(GameState.InProgress, board.Model.GameState);
        }

        // Tests that visiting a bomb ends the game.
        [Fact]
        public void TestVisitBombCell()
        {
            Board board = new Board(2);

            board.Model.Cells[0, 0].IsBomb = true;

            board.VisitCell(0, 0);

            Assert.Equal(GameState.Lost, board.Model.GameState);
        }

        // Tests that a flag can be placed and removed.
        [Fact]
        public void TestFlagCell()
        {
            Board board = new Board(2);

            board.FlagCell(0, 0);

            Assert.True(board.Model.Cells[0, 0].IsFlagged);

            board.FlagCell(0, 0);

            Assert.False(board.Model.Cells[0, 0].IsFlagged);
        }

        // Tests that the player wins after visiting safe cells
        // and correctly flagging the bomb.
        [Fact]
        public void TestDetermineGameStateWin()
        {
            Board board = new Board(2);

            // Place one bomb and flag it.
            board.Model.Cells[0, 0].IsBomb = true;
            board.FlagCell(0, 0);

            // Visit every safe cell.
            board.VisitCell(0, 1);
            board.VisitCell(1, 0);
            board.VisitCell(1, 1);

            Assert.Equal(GameState.Won, board.Model.GameState);
        }

        // Tests that a special reward is placed on a safe cell.
        [Fact]
        public void TestSetupSpecialReward()
        {
            Board board = new Board(5);

            board.Model.Cells[0, 0].IsBomb = true;

            board.SetupSpecialReward();

            bool rewardFound = false;

            // Search the board for the special reward.
            foreach (CellModel cell in board.Model.Cells)
            {
                if (cell.HasSpecialReward)
                {
                    rewardFound = true;
                    Assert.False(cell.IsBomb);
                }
            }

            Assert.True(rewardFound);
        }

        // Tests that visiting a reward cell gives the player a reward.
        [Fact]
        public void TestCollectSpecialReward()
        {
            Board board = new Board(3);

            board.Model.Cells[0, 0].HasSpecialReward = true;

            board.VisitCell(0, 0);

            Assert.Equal(1, board.Model.RewardsRemaining);
            Assert.False(board.Model.Cells[0, 0].HasSpecialReward);
        }

        // Tests that a special reward can identify a bomb.
        [Fact]
        public void TestUseSpecialBonus()
        {
            Board board = new Board(2);

            board.Model.RewardsRemaining = 1;
            board.Model.Cells[0, 0].IsBomb = true;

            bool result = board.UseSpecialBonus(0, 0);

            Assert.True(result);
            Assert.Equal(0, board.Model.RewardsRemaining);
        }
    
     // Tests that FloodFill reveals connected empty cells recursively.
        [Fact]
        public void TestFloodFillRevealsConnectedCells()
        {
            // Arrange
            Board board = new Board(5);

            // Place one bomb in the corner.
            board.Model.Cells[0, 0].IsBomb = true;

            // Count the neighboring bombs.
            board.CountBombsNearby();

            // Act
            board.VisitCell(2, 2);

            // Assert
            Assert.True(board.Model.Cells[2, 2].IsVisited);
            Assert.True(board.Model.Cells[1, 1].IsVisited);
            Assert.False(board.Model.Cells[0, 0].IsVisited);
        }

        // Tests that FloodFill does not reveal flagged cells.
        [Fact]
        public void TestFloodFillDoesNotRevealFlaggedCell()
        {
            // Arrange
            Board board = new Board(5);

            board.Model.Cells[0, 0].IsBomb = true;
            board.Model.Cells[4, 4].IsFlagged = true;

            board.CountBombsNearby();

            // Act
            board.VisitCell(2, 2);

            // Assert
            Assert.True(board.Model.Cells[2, 2].IsVisited);
            Assert.True(board.Model.Cells[4, 4].IsFlagged);
            Assert.False(board.Model.Cells[4, 4].IsVisited);
        }
    }
}