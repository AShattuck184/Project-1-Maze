using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShattuckA___Project_1
{
    internal interface ICharacter
    {
        public void Attack(ICharacter target);

        public void TakeDamage(int amount);
    }
}
