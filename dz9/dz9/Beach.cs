namespace dz9
{
    internal class Beach : IGame
    {
        public void Play(string teamName)
        {
            Console.WriteLine($"Игра на пляже началась! Команда: {teamName}");
        }
    }
}
