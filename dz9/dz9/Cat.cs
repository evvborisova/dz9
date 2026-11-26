namespace dz9
{
    public class Cat : IGame
    {
        public void Play(string teamName)
        {
            Console.WriteLine($"Игра с котом началась! Команда: {teamName}");
        }
    }
}
