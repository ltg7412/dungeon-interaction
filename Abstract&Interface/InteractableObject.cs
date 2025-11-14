using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstract_Interface
{
    internal abstract class InteractableObject
    {
        internal string Name;
        protected List<Interaction> interactions = new();

        internal InteractableObject(string name) { Name = name; }
        private void listInteractions()
        {
            for (int i = 0; i < interactions.Count; i++)
            {
                Interaction interaction = interactions[i];
                Console.WriteLine($"{i+1}. {interaction.Description}");
            }
        }
        private void interact(int interactionIndex)
        {
            interactions[interactionIndex].Interact();
        }

        internal void PromptInteraction()
        {
            listInteractions();
            int interactionIndex = Utility.UserInputInt(1, interactions.Count) - 1;
            interact(interactionIndex);
        }
    }
}
