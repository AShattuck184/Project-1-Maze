using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShattuckA___Project_1
{
    internal class Player : ICharacter
    {
        public int pHealth { get; set; } // Player's current health
        public List<Weapon> inventory { get; private set; } // Player's inventory
        public (int x, int y) currentPosition { get; set; } // Player's current location

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="health"></param>
        /// <param name="startPosition"></param>
        public Player(int health, (int x, int y) startPosition)
        {
            pHealth = health;
            currentPosition = startPosition;
            inventory = new List<Weapon>();
        }

        /// <summary>
        /// Depending on w, a, s, or d, the player will move a certain direction
        /// </summary>
        /// <param name="direction"></param>
        /// <param name="maze"></param>
        public void Move(char direction, Maze maze)
        {
            (int x, int y) newPosition = currentPosition;

            switch (direction)
            {
                case 'w':
                    newPosition = (currentPosition.x - 1, currentPosition.y);
                    break;
                case 's':
                    newPosition = (currentPosition.x + 1, currentPosition.y);
                    break;
                case 'a':
                    newPosition = (currentPosition.x, currentPosition.y - 1);
                    break;
                case 'd':
                    newPosition = (currentPosition.x, currentPosition.y + 1);
                    break;
                default:
                    Console.WriteLine("\nInvalid input. Please use W, A, S, or D.");
                    return;
            }

            // If it's a vaild movement, move to the new tile
            if (maze.IsValidMove(newPosition))
            {
                currentPosition = newPosition;
                Console.WriteLine($"\nPlayer moved to position {currentPosition}.");
            }
            // If not, tell user that they can't
            else
            {
                Console.WriteLine("\nUnable to move in that direction.");
            }
        }

        /// <summary>
        /// Apply the picked-up item's effect
        /// </summary>
        /// <param name="item"></param>
        public void PickUpItem(Item item)
        {
            item.ApplyEffect(this);
        }

        /// <summary>
        /// Deals damage to the targeted monster
        /// </summary>
        /// <param name="target"></param>
        public void Attack(ICharacter target)
        {
            // Checks if the inventory has any weapons & if it's empty, the player’s attack will default to 5
            int damage = inventory.Any() ? inventory.Max(Weapon => Weapon.attackMod) : 5;
            
            // Tells the user how much damage was dealt to the monster
            Console.WriteLine($"Player deals {damage} damage to the monster.");

            // Monster takes damage
            target.TakeDamage(damage);
        }

        /// <summary>
        /// Player takes damage from monster
        /// </summary>
        /// <param name="amount"></param>
        public void TakeDamage(int amount)
        {
            pHealth -= amount;
        }
    }
}
