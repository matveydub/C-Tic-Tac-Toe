using System.Diagnostics;
using System.Runtime.Intrinsics.X86;

/*
Mission 1: Don't Repeat Yourself
Right now, you have separate but almost identical blocks of code for Player 1 and Player 2 when checking and placing a square.
Your goal: Combine these into a single block of code that handles the turn regardless of which player is active.
Hint: Decide which symbol to use before placing it.

Mission 2: Stop the Crashes
If a user types a word instead of a number, or types a number larger than 9, the game crashes.
Your goal: Prevent the crash, tell the user the input is bad, and ask them to try again.
Hint: Look up TryParse.

Mission 3: Handle the Draw
If the board fills up and nobody wins, the game loops forever because there are no valid moves left.
Your goal: Detect when the game is a tie and gracefully end the loop.
Hint: Keep a count.

Mission 4: Smarter Win Checking
Your CheckWin method explicitly looks for three Xs, and then explicitly looks for three Os.
Your goal: Determine if someone won without caring if it is an X or an O.
Hint: A win just means three squares in a row match each other, as long as they are not empty dashes.
*/

namespace TicTacToe
{
    internal class Program
    {
        static void DrawBoard(string[] squares)
        {
            int i = 0;
            foreach (var square in squares)
            {
                Console.Write(square + " ");
                if (i == 2 || i == 5)
                {
                    Console.WriteLine();
                }
                i++;
            }
        }
        static bool CheckWin(string[] squares)
        {
            int[,] conditions = {
                {0, 1, 2}, {3, 4, 5}, {6, 7, 8},
                {0, 3, 6 }, {1, 4, 7}, {2, 5, 8},
                {0, 4, 8 }, {2, 4, 6 }
            };
            for (int i = 0; i < conditions.GetLength(0); i++)
            {
                if (squares[conditions[i, 0]] == squares[conditions[i, 1]] && squares[conditions[i, 0]] == squares[conditions[i, 2]] && squares[conditions[i, 0]] != "-")
                {
                    return true;
                }
            }
            return false;
        }
        static void Main(string[] args)
        {
            string[] squares = { "-", "-", "-", "-", "-", "-", "-", "-", "-" };
            int choice;
            bool success;
            int player = 1;
            string symbol = "X";
            int turnCount = 1;

            while (true)
            {
                DrawBoard(squares);

                Console.Write("\nEnter your square: ");
                success = int.TryParse(Console.ReadLine(), out choice);

                if (success && choice > 0 && choice < 10 && squares[choice - 1] == "-")
                {
                    squares[choice - 1] = symbol;
                    turnCount++;
                    Console.Clear();
                }
                else
                {
                    Console.WriteLine("Wrong input. Try again.");
                    continue;
                }


                if (CheckWin(squares))
                {
                    Console.Clear();
                    DrawBoard(squares);
                    Console.WriteLine($"\nPlayer {player} wins!");
                    break;
                }
                if (turnCount > 9)
                {
                    Console.Clear();
                    DrawBoard(squares);
                    Console.WriteLine("\nDraw!");
                    break;
                }

                if (player == 1)
                {
                    player = 2;
                    symbol = "O";
                }
                else
                {
                    player = 1;
                    symbol = "X";
                }
            }
        }
    }
}
