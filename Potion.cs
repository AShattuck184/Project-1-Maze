using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShattuckA___Project_1
{
    internal class Potion : Item
    {
        public int healAmt { get; set; } // Amount the potion heals
        
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="name"></param>
        /// <param name="healAmount"></param>
        public Potion(string name, int healAmount)
        {
            Name = name;
            healAmt = healAmount;
            effect = $"Restores {healAmt} health.";
        }

        /// <summary>
        /// Apply the potion's effect to the player & heal the player
        /// </summary>
        /// <param name="player"></param>
        public override void ApplyEffect(Player player)
        {
            Console.WriteLine($"{Name} picked up. {effect}");
            player.pHealth += healAmt;
        }
    }
}
