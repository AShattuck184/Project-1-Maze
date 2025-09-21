using System.Xml;

namespace ShattuckA___Project_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Greet the user
            Console.WriteLine("Hello, Player!\nWelcome to 'The Maze'!");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n(Please ensure that your caps lock is off.)");
            Console.ResetColor();

            int pickX = 0;
            int pickY = 0;
            bool valid1 = false;
            bool valid2 = false;

            // Have the user pick the height of the maze
            Console.WriteLine("\nHow tall would you like the maze to be? (Limit: 1 || 30)");

            // If the user doesn't type an int for the x coordinate, have them try again.
            while (!valid1)
            {
                string xChoice = Console.ReadLine();

                if (int.TryParse(xChoice, out pickX))
                {
                    valid1 = true;
                    // If the user's input is valid, make sure it isn't too big or small then exit the loop
                    while (pickX > 30 || pickX < 1)
                    {
                        Console.WriteLine("That number is outside of the limit. Please pick a different height.");
                        pickX = Convert.ToInt32(Console.ReadLine());
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a valid integer.");
                }
            }

            // Have the user pick the width of the maze
            Console.WriteLine("How wide would you like the maze to be? (Limit: 4 || 80)");

            // If the user doesn't type an int for the y coordinate, have them try again.
            while (!valid2)
            {
                string yChoice = Console.ReadLine();

                if (int.TryParse(yChoice, out pickY))
                {
                    valid2 = true;
                    // If the user's input is valid, make sure it isn't too big or small then exit the loop
                    while (pickY > 80 || pickY < 4)
                    {
                        Console.WriteLine("That number is outside of the limit. Please pick a different height.");
                        pickY = Convert.ToInt32(Console.ReadLine());
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a valid integer.");
                }
            }

            // Have user press [ENTER] to start the maze
            Console.WriteLine("\nPress [ENTER] to start.");

            // Creates maze using user picks
            Maze maze = new Maze(pickX, pickY);

            // Creates base player, health, and start location
            Player player = new Player(50, (0, 0));

            // Runs the maze code until something tells it to stop
            bool gameRunning = true;
            while (gameRunning)
            {
                Console.ReadLine();
                
                // Clears the console
                Console.Clear();

                // Displays the maze
                DisplayMaze(maze, player);

                // Tell the user what buttons to press to move & use input to move player
                Console.WriteLine("\nUse W, A, S, D to move.");
                char input = Console.ReadKey().KeyChar;
                player.Move(input, maze);

                // Gets what tile the player is on
                Tile currentTile = maze.Tiles[player.currentPosition.x, player.currentPosition.y];

                // If tile has an item on it, pick it up
                if (currentTile.item != null)
                {
                    player.PickUpItem(currentTile.item);
                    currentTile.item = null;
                }

                // If tile has a monster on it, begin a battle
                if (currentTile.monster != null)
                {
                    Battle(player, currentTile.monster);

                    // If monster's health is 0 or lower, monster is no longer on the tile
                    if(currentTile.monster.mHealth <= 0)
                    {
                        currentTile.monster = null;
                    }

                    // If player's health is 0 or lower, say game over and end the game
                    if (player.pHealth <= 0)
                    {
                        Console.ForegroundColor = ConsoleColor.DarkRed;
                        Console.WriteLine("Game Over.");
                        gameRunning = false;
                        Console.ResetColor();
                    }
                }

                // If the player is at the exit, congratulate them and end the game
                if (player.currentPosition == maze.exitPosition)
                {
                    Console.WriteLine("You found the exit! Hooray!");
                    gameRunning = false;
                }

                Console.WriteLine("Press [ENTER] to continue.");
            }
        }

        /// <summary>
        /// Prints out the maze and what each tile has on it
        /// </summary>
        /// <param name="maze"></param>
        /// <param name="player"></param>
        static void DisplayMaze(Maze maze, Player player)
        {
            // Print out the maze and the player's current position
            for (int x = 0; x < maze.Tiles.GetLength(0); x++)
            {
                for (int y = 0; y < maze.Tiles.GetLength(1); y++)
                {
                    // Check if the current tile is where the player is standing
                    if (player.currentPosition == (x, y))
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.Write("P"); // Player
                        Console.ResetColor();
                    }

                    // If the tile is a wall, put # to represent it
                    else if (maze.Tiles[x, y].IsWall)
                    {
                        Console.Write("#"); // Wall
                    }
                    
                    // If the tile is the exit, put E to represent it
                    else if (maze.Tiles[x, y].IsExit)
                    {
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.Write("E"); // Exit
                        Console.ResetColor();
                    }

                    // If the tile has a monster on it, put M to represent it
                    else if (maze.Tiles[x, y].monster != null)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write("M"); // Monster
                        Console.ResetColor();
                    }

                    // If the tile has an item on it, put I to represent it
                    else if (maze.Tiles[x, y].item != null)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write("I"); // Item
                        Console.ResetColor();
                    }

                    // If the tile is empty, put a space to represent the pathway
                    else
                    {
                        Console.Write(" "); // Empty space
                    }
                }
                Console.WriteLine(); // Blank line at the end of each row
            }
        }

        /// <summary>
        /// When the player lands on a tile with a monster, begin a battle that doesn't end until either the monster or player dies
        /// </summary>
        /// <param name="player"></param>
        /// <param name="monster"></param>
        static void Battle(Player player, Monster monster)
        {
            // Let user know a monster appeared
            Console.WriteLine($"A wild {monster.GetType().Name} has appeared!");

            // While player & monster are still alive, keep attacking
            while (player.pHealth > 0 && monster.mHealth > 0)
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("You attack the monster!");
                Console.ForegroundColor = ConsoleColor.Yellow;
                player.Attack(monster);
                Console.WriteLine($"Monster's health is now {monster.mHealth}.");
                Console.ResetColor();

                // If monster dies, let the user know and end the battle
                if (monster.mHealth <= 0)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("The monster has died!");
                    Console.ResetColor();
                    Console.WriteLine("Press [ENTER] to continue.");
                    Console.ReadLine();
                    Console.Clear();
                    return;
                }

                // Get monster's attack damage, & let the player know that the monster has attacked
                monster.Attack(player);
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("The monster attacked you!");

                // If player is still alive, let the user know their current health
                if (player.pHealth > 0)
                {
                    Console.WriteLine($"Your health is now at {player.pHealth}.");
                }

                // If player's health is at or below 0, tell the user
                else if (player.pHealth <= 0)
                {
                    Console.WriteLine("Your health is now at 0.");
                }
                Console.ResetColor();

                // If player's health is at or below 0, tell the user and end the battle
                if (player.pHealth <= 0)
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("The monster has killed you...");
                    Console.ResetColor();
                    return;
                }
            }
        }
    }
}
