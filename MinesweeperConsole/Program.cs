
/*
 * Nejla Yber
 * CST-250
 * Interactive Console Minesweeper
 * Milestone 4
 */

using System;
using MinesweeperLibrary.BusinessLogicLayer;
using MinesweeperLibrary.Models;

namespace MinesweeperConsole
{
    internal class Program
    {
        // Main method starts the Minesweeper application.
        static void Main(string[] args)
        {
            // Welcome the player.
            Console.WriteLine("Welcome to Minesweeper!");

            // Ask the player to enter the board size.
            Console.Write("Enter board size (5 to 15): ");

            int size;

            // Check whether the board size is valid.
            if (!int.TryParse(Console.ReadLine(), out size) ||
                size < 5 || size > 15)
            {
                // Use a 10 x 10 board if the entry is invalid.
                size = 10;
                Console.WriteLine("Invalid size. The board will be 10 x 10.");
            }

            // Display the difficulty options.
            Console.WriteLine("\nChoose difficulty:");
            Console.WriteLine("1 - Easy");
            Console.WriteLine("2 - Medium");
            Console.WriteLine("3 - Hard");
            Console.Write("Enter choice: ");

            int difficulty;

            // Check whether the difficulty is valid.
            if (!int.TryParse(Console.ReadLine(), out difficulty) ||
                difficulty < 1 || difficulty > 3)
            {
                // Select Easy if the entry is invalid.
                difficulty = 1;
                Console.WriteLine("Invalid choice. Easy difficulty selected.");
            }

            // Create a new game board.
            Board board = new Board(size);

            // Save the selected difficulty.
            board.Model.Difficulty = difficulty;

            // Use the abstract GameBoard class.
            GameBoard gameBoard = board;

            // Set up the game board.
            gameBoard.SetupBombs();
            gameBoard.CountBombsNearby();
            board.SetupSpecialReward();

            // Start the game.
            PlayGame(board);
        }

        // Runs the game until the player wins or loses.
        static void PlayGame(Board board)
        {
            // Continue while the game is in progress.
            while (board.Model.GameState == GameState.InProgress)
            {
                // Display the current board.
                PrintBoard(board);

                // Display the available actions.
                Console.WriteLine("\nChoose an action:");
                Console.WriteLine("1 - Visit a cell");
                Console.WriteLine("2 - Flag or unflag a cell");
                Console.WriteLine("3 - Use a special reward");
                Console.Write("Enter your choice: ");

                // Read the player's choice.
                string? choice = Console.ReadLine();

                // Check whether the action is valid.
                if (choice != "1" && choice != "2" && choice != "3")
                {
                    Console.WriteLine("Invalid action. Please choose 1, 2, or 3.");
                    continue;
                }

                // Ask for the row number.
                Console.Write("Enter row: ");

                if (!int.TryParse(Console.ReadLine(), out int row))
                {
                    Console.WriteLine("Invalid row. Please enter a number.");
                    continue;
                }

                // Ask for the column number.
                Console.Write("Enter column: ");

                if (!int.TryParse(Console.ReadLine(), out int column))
                {
                    Console.WriteLine("Invalid column. Please enter a number.");
                    continue;
                }

                try
                {
                    // Perform the action selected by the player.
                    if (choice == "1")
                    {
                        // Check whether the selected cell contains a reward.
                        bool collectedReward =
                            board.Model.Cells[row, column].HasSpecialReward;

                        // Visit the selected cell.
                        bool wasVisited = board.VisitCell(row, column);

                        // Display the result.
                        if (wasVisited)
                        {
                            Console.WriteLine("Cell visited successfully.");

                            // Display a message when a reward is collected.
                            if (collectedReward)
                            {
                                Console.WriteLine("Congratulations! You collected a special reward!");
                            }
                        }
                        else
                        {
                            Console.WriteLine("This cell cannot be visited.");
                        }
                    }
                    else if (choice == "2")
                    {
                        // Place a flag or remove an existing flag.
                        bool wasFlagged = board.FlagCell(row, column);

                        // Display the result.
                        if (wasFlagged)
                        {
                            Console.WriteLine("Flag updated successfully.");
                        }
                        else
                        {
                            Console.WriteLine("This cell cannot be flagged.");
                        }
                    }
                    else if (choice == "3")
                    {
                        // Use one reward to check the selected cell.
                        bool hasBomb = board.UseSpecialBonus(row, column);

                        // Display the reward result.
                        if (hasBomb)
                        {
                            Console.WriteLine("This cell contains a bomb!");
                        }
                        else
                        {
                            Console.WriteLine("This cell is safe!");
                        }
                    }
                }
                // Handle invalid row or column coordinates.
                catch (ArgumentOutOfRangeException)
                {
                    Console.WriteLine("Please enter valid board coordinates.");
                }
                // Handle actions that cannot be completed.
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            // Display the final board.
            PrintBoard(board);

            // Display the final game result.
            if (board.Model.GameState == GameState.Won)
            {
                Console.WriteLine("\nCongratulations! You won!");
            }
            else
            {
                Console.WriteLine("\nGame over! You hit a bomb.");
            }

            // Thank the player.
            Console.WriteLine("Thank you for playing!");
        }

        // Displays the game board.
        static void PrintBoard(Board board)
        {
            // Get the board size.
            int size = board.Model.Size;

            // Display the column headings.
            Console.Write("\n    ");

            for (int column = 0; column < size; column++)
            {
                Console.Write($"{column,3}");
            }

            // Draw the top border.
            Console.WriteLine();
            Console.WriteLine("   +" + new string('-', size * 3) + "+");

            // Display each row.
            for (int row = 0; row < size; row++)
            {
                Console.Write($"{row,2} |");

                // Display each cell in the row.
                for (int column = 0; column < size; column++)
                {
                    // Get the current cell.
                    CellModel cell = board.Model.Cells[row, column];

                    string symbol;

                    // Display a flag.
                    if (cell.IsFlagged)
                    {
                        symbol = "F";
                    }
                    // Display a question mark for hidden cells.
                    else if (!cell.IsVisited)
                    {
                        symbol = "?";
                    }
                    // Display a bomb if the cell was visited.
                    else if (cell.IsBomb)
                    {
                        symbol = "B";
                    }
                    // Display a dot when there are no nearby bombs.
                    else if (cell.NumberOfBombNeighbors == 0)
                    {
                        symbol = ".";
                    }
                    // Display the number of nearby bombs.
                    else
                    {
                        symbol = cell.NumberOfBombNeighbors.ToString();
                    }

                    // Set the cell color.
                    if (symbol == "F")
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                    }
                    else if (symbol == "B")
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                    }
                    else if (symbol == "?")
                    {
                        Console.ForegroundColor = ConsoleColor.Gray;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                    }

                    // Display the cell.
                    Console.Write($"{symbol,3}");

                    // Reset the console color.
                    Console.ResetColor();
                }

                // Draw the right border.
                Console.WriteLine(" |");
            }

            // Draw the bottom border.
            Console.WriteLine("   +" + new string('-', size * 3) + "+");

            // Display the available rewards.
            Console.WriteLine(
                $"Rewards remaining: {board.Model.RewardsRemaining}");
        }
    }
}