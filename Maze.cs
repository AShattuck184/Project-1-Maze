using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShattuckA___Project_1
{
    internal class Maze
    {
        public Tile[,] Tiles { get; set; }
        public (int x, int y) exitPosition {  get; private set; } // Exit coordinates
        private Random random = new Random();

        private int width; // Width of maze
        private int height; // Height of maze
        private bool[,] visited; // Tiles visited

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="width"></param>
        /// <param name="height"></param>
        public Maze(int width, int height)
        {
            this.width = width;
            this.height = height;
            Tiles = new Tile[width, height];
            visited = new bool[width, height];

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    Tiles[x, y] = new Tile(true);
                }
            }

            // Creates the maze using (0, 0) as the start position
            CreateMaze(0, 0);

            // Places the exit
            exitPosition = PlaceExit();
            Tiles[exitPosition.x, exitPosition.y].IsExit = true;

            // Places items and monsters
            Places();
        }

        /// <summary>
        /// Creates the maze
        /// </summary>
        /// <param name="startX"></param>
        /// <param name="startY"></param>
        private void CreateMaze(int startX, int startY)
        {
            visited[startX, startY] = true;
            Tiles[startX, startY].IsWall = false; // Prevents a wall from being at the start

            var directions = new List<(int x, int y)> { (-1, 0), (1, 0), (0, -1), (0, 1) };
            directions = ShuffleList(directions);

            foreach (var (dx, dy) in directions)
            {
                int newX = startX + dx * 2;
                int newY = startY + dy * 2;

                // If the coordinates are in bounds & haven't been visited, mark is at not a wall and create the maze   //MAYBE GET RID OF THIS COMMENT
                if (IsInBounds(newX, newY) && !visited[newX, newY])
                {
                    Tiles[startX + dx, startY + dy].IsWall = false;
                    CreateMaze(newX, newY);
                }
            }
        }

        /// <summary>
        /// Randomizes a list
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list"></param>
        /// <returns>A shuffled list</returns>
        private List<T> ShuffleList<T>(List<T> list)
        {
            int n = list.Count;
            for (int i = n - 1; i > 0; i--)
            {
                int j = random.Next(0, i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
            return list;
        }

        /// <summary>
        /// Returns a bool that says if the coordinates are in bounds
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <returns>A bool that says if the coordinates are in bounds</returns>
        private bool IsInBounds(int x, int y)
        {
            return x >= 0 && x < width && y >= 0 && y < height;
        }

        /// <summary>
        /// Places the exit
        /// </summary>
        /// <returns>The coordinates for the exit</returns>
        private (int x, int y) PlaceExit()
        {
            List<(int x, int y)> openTiles = new List<(int x, int y)>();
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    if (!Tiles[x, y].IsWall && !(x == 0 && y == 0)) // Don't include start tile
                    {
                        openTiles.Add((x, y));
                    }
                }
            }
            // Randomly choose a place for the exit from the list of available tiles
            return openTiles[random.Next(0, openTiles.Count)];
        }

        /// <summary>
        /// Get monster and item counts & place them around the maze
        /// </summary>
        private void Places()
        {
            int itemCount = (int)(width * height * 0.03); // 3% of tiles have items
            int monsterCount = (int)(width * height * 0.03); // 3% of tiles have monsters

            // While i < itemCount, place items randomly
            for (int i = 0; i < itemCount; i++)
            {
                PlaceRandomItem();
            }

            // While i < monsterCount, place monsters randomly
            for (int i = 0; i < monsterCount; i++)
            {
                PlaceRandomMonster();
            }
        }

        /// <summary>
        /// Places items randomly throughout the maze
        /// </summary>
        private void PlaceRandomItem()
        {
            int x, y;
            do
            {
                x = random.Next(0, width);
                y = random.Next(0, height);
            }
            while (Tiles[x, y].IsWall || Tiles[x, y].item != null || (x == 0 && y == 0)); // Avoid walls, existing items, and the start
            
            Tiles[x, y].item = new Potion("Health Potion", random.Next(3, 10));
            Tiles[x, y].item = new Weapon("Sword", random.Next(6, 8)); 
                                                                       
        }

        /// <summary>
        /// Places monsters randomly throughout the maze
        /// </summary>
        private void PlaceRandomMonster()
        {
            int x, y;
            do
            {
                x = random.Next(0, width);
                y = random.Next(0, height);
            }
            while (Tiles[x, y].IsWall || Tiles[x, y].monster != null || (x == 0 && y == 0)); // Avoid walls, existing monsters, and the start

            // Creates the base monster, health, and randomized attack power
            Tiles[x, y].monster = new Monster(30, random.Next(3, 8));
        }

        /// <summary>
        /// Checks to see if the player's move is valid
        /// </summary>
        /// <param name="position"></param>
        /// <returns>A bool that says if the player's movement is valid</returns>
        public bool IsValidMove((int x, int y) position)
        {
            return position.x >= 0 && position.x < Tiles.GetLength(0) &&
                position.y >= 0 && position.y < Tiles.GetLength(1) &&
                !Tiles[position.x, position.y].IsWall;
        }
    }
}
