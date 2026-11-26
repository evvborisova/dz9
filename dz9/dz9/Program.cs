namespace dz9
{
    class Program
    {
        static void Main(string[] args)
        {
            BigRaces bigRaces = new BigRaces();

            bigRaces.AddGame(new Slide());
            bigRaces.AddGame(new Cat());
            bigRaces.AddGame(new Beach());
            bigRaces.AddGame(new Sea());
            bigRaces.AddGame(new Fishing());
            bigRaces.AddGame(new Postman());
            bigRaces.AddGame(new Mousetrap());

            bigRaces.AddTeam(new Team("Россия", 15));
            bigRaces.AddTeam(new Team("Франция", 15));
            bigRaces.AddTeam(new Team("Китай", 15));
            bigRaces.AddTeam(new Team("Казахстан", 15));

            Console.WriteLine("БОЛЬШИЕ ГОНКИ");
            bigRaces.StartGames();

            Console.WriteLine("Новая игра для всех команд:");
            BigRaces newRaces = new BigRaces();

            newRaces.AddTeam(new Team("Россия", 15));
            newRaces.AddTeam(new Team("Франция", 15));
            newRaces.AddTeam(new Team("Китай", 15));
            newRaces.AddTeam(new Team("Казахстан", 15));

            bigRaces.StartGames();
        }
    }
}
