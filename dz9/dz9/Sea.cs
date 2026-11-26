namespace dz9
{
    public class Sea : IGame
    {
        public void Play(string teamName)
        {
            Console.WriteLine($"Игра в море началась! Команда: {teamName}");
        }
    }
}
