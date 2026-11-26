namespace dz9
{
    public class Team
    {
        public string Name { get; set; }
        public int Player {  get; set; }

        public Team(string name, int player)
        {
            Name = name;
            Player = player;
        }
    }
}
