using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsAbstractClassExample
{
    internal interface IBonus
    {
        // In Interface the method is by default abstract and public and we cannot declare the method as static,virtual or override.
        void GiveBonus();
    }
}
