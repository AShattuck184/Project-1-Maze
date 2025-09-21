using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShattuckA___Project_1
{
    internal abstract class Item
    {
        public string Name { get; set; }
        public string effect { get; set; }

        public abstract void ApplyEffect(Player player);
    }
}
