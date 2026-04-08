namespace Constructors_Voirin_Eric
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Game myGame = new Game("Pokemon X", "E for Everyone");

            Console.WriteLine($"My favorite game is {myGame.title} and it is rated {myGame.genre}!");

            Game myOtherGame = new Game("Unkown Title");

            Console.WriteLine($"My other favorite game is {myOtherGame.title} and it is rated {myOtherGame.genre}!");
        }
    }
}
