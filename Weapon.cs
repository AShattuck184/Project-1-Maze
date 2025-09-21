using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShattuckA___Project_1
{
    internal class Weapon : Item
    {
        public int attackMod { get; set; } // Weapon's attack modifier

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="name"></param>
        /// <param name="attackModifier"></param>
        public Weapon(string name, int attackModifier)
        {
            Name = name;
            attackMod = attackModifier;
            effect = $"Attack has been set to {attackModifier}";
        }

        /// <summary>
        /// Apply the weapon's effect to the player & adds it to the inventory
        /// </summary>
        /// <param name="player"></param>
        public override void ApplyEffect(Player player)
        {
            Console.WriteLine($"{Name} picked up. {effect}");
            player.inventory.Add(this);
        }
    }
}
