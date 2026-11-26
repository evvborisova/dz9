namespace dz9
{
    public class Fishing : IGame
    {
        public void Play(string teamName)
        {
            Console.WriteLine($"Игра в рыбалку началась! Команда: {teamName}");
        }
    }
}
