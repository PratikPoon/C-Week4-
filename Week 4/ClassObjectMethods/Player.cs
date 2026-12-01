namespace ClassObjectMethods
{
    public class Player
    {
        public string PlayerName = "Unknown";
        public int level = 1;
        public int health = 100;
         
        public Player()
        {
            Console.WriteLine("Default constructor called");
        }
        public Player(string name, int level, int health)
        {
            PlayerName = name;
            this.level = level;
            this.health = health;
            
        }
    }
}