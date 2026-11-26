namespace dz9
{
    public class Slide : IGame
    {
        public void Play(string teamName)
        {
            Console.WriteLine($"Игра на горке началась! Команда: {teamName}");
        }
    }
}
