namespace dz9
{
    internal class Mousetrap : IGame
    {
        public void Play(string teamName)
        {
            Console.WriteLine($"Игра в мышеловку началась! Команда: {teamName}");
        }
    }
}
