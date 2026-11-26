namespace dz9
{
    public class BigRaces
    {
        private List<IGame> games = new List<IGame>();
        private List<Team> teams = new List<Team>();

        public void AddGame(IGame game)
        {
            games.Add(game);
        }

        public void AddTeam(Team team)
        {
            teams.Add(team);
        }

        public void StartGames()
        {
            Random random = new Random();

            var selectedGames = games
                .OrderBy(x => random.Next())
                .Take(6);

            foreach (IGame game in selectedGames)
            {
                Console.WriteLine("Новое испытание!");

                foreach (Team team in teams)
                {
                    game.Play(team.Name);
                }
            }
        }

    }
}
