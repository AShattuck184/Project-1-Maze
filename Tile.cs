using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShattuckA___Project_1
{
    internal class Tile
    {
        public bool IsWall {  get; set; }
        public Item item { get; set; }
        public Monster monster { get; set; }
        public bool IsExit { get; set; }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="isWall"></param>
        public Tile(bool isWall)
        {
            IsWall = isWall;
            item = null;
            monster = null;
            IsExit = false;
        }
    }
}
