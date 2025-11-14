using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstract_Interface
{
    internal abstract class Interaction
    {
        internal string Description;
        protected Interaction(string description)
        {
            Description = description;
        }
        internal abstract void Interact();
    }
}
