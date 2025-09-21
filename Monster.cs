using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShattuckA___Project_1
{
    internal class Monster : ICharacter
    {
        public int mHealth { get; set; } // Monster's current health
        public int AttackPower { get; set; } // Monster's attack power

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="health"></param>
        /// <param name="attackPower"></param>
        public Monster(int health, int attackPower)
        {
            mHealth = health;
            AttackPower = attackPower;
        }

        /// <summary>
        /// Monster attacks the player
        /// </summary>
        /// <param name="target"></param>
        public void Attack(ICharacter target)
        {
            Console.WriteLine($"Monster deals {AttackPower} damage to the player.");
            target.TakeDamage(AttackPower);
        }

        /// <summary>
        /// Monster takes damage from player
        /// </summary>
        /// <param name="amount"></param>
        public void TakeDamage(int amount)
        {
            mHealth -= amount;
            if (mHealth <= 0)
            {
                Console.WriteLine("Huzzah! The monster has died!");
            }
        }
    }
}
