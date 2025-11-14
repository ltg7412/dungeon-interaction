namespace Abstract_Interface
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<InteractableObject> gameObjects = new List<InteractableObject>
            {
                new Cat("Tom"),
                new Cat("Jeff")
            };

            foreach (InteractableObject gameObject in gameObjects)
            {
                Utility.PrintInfo($"You encounter {gameObject.Name}:");
                gameObject.PromptInteraction();
            }
        }
    }
}
