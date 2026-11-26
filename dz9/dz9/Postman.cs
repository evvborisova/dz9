namespace dz9
{
    public class Postman : IGame
    {
        public void Play(string teamName)
        {
            Console.WriteLine($"Игра в почтальона началась! Команда: {teamName}");
        }
    }
}
