using blolok_club;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;

namespace blolok_club
{
    internal class PlayerStats:Base
    {
        private static int ID = 0;
        private int id;
        private Player player_id;
        private Match match_id;
        private int goals;
        private int assists;
        private int yellowCards;
        private int redCards;
        public int GetId()
        {
            return id;
        }
        public PlayerStats()
        {
            id = ++ID;
            setplayer(Program.players);
            setMath(Program.matches);
            SetGoals();
            SetAssists();
            SetYellowCards();
            SetRedCards();

            
        }

        public PlayerStats(Player player_id, Match match_id, int goals, int assists, int yellowCards, int redCards)
        {
            id = ++ID;
            this.player_id = player_id;
            this.match_id = match_id;
            this.goals = goals;
            this.assists = assists;
            this.yellowCards = yellowCards;
            this.redCards = redCards;
        }

        public void Display()
        {
            Console.WriteLine("-----Player Stats-----");
            Console.WriteLine($"player name :{player_id.getFullName()}");
            Console.WriteLine($"Match ID :{match_id.GetId()}");
            Console.WriteLine($"goals:{goals}");
            Console.WriteLine($"assists:{assists}");
            Console.WriteLine($"yellowCards:{yellowCards}");
            Console.WriteLine($"redCards:{redCards}");
        }
   
        public void setplayer(List<Player> stadia)
        {




            if (stadia.Count > 0)
            {
                Console.WriteLine("Available Player:");
                foreach (var c in stadia)
                {
                    Console.WriteLine($"ID: {c.GetId()}, Name: {c.getFullName()}");
                }

                WriteLine("Enter the Player ID :");
                int selectedId; Base.check(out selectedId);

                // البحث عن العميل في القائمة
                var foundClient = stadia.Find(c => c.GetId() == selectedId);

                if (foundClient != null)
                {
                    this.player_id = foundClient;
                }
                else
                {
                    Console.WriteLine("There are no Player available. A new Player will be created..");
                    Player news = new Player(); // استدعاء كونستركتور client
                    stadia.Add(news);
                    this.player_id = news;
                }
            }
            else
            {
                Console.WriteLine("There are no Player available. A new Player will be created..");
                Player news = new Player(); // استدعاء كونستركتور client
                stadia.Add(news);
                this.player_id = news;
            }

        }
        public void setMath(List<Match> matches)
        {




            if (matches.Count > 0)
            {
                Console.WriteLine("Available Match:");
                foreach (var c in matches)
                {
                    Console.WriteLine($"ID: {c.GetId()} ");
                }

                WriteLine("Enter the Match ID :");
                int selectedId; Base.check(out selectedId);

                // البحث عن العميل في القائمة
                var foundClient = matches.Find(c => c.GetId() == selectedId);

                if (foundClient != null)
                {
                    this.match_id = foundClient;
                }
                else
                {
                    Console.WriteLine("There are no Player available. A new Player will be created..");
                    Match news = new Match(); // استدعاء كونستركتور client
                    matches.Add(news);
                    this.match_id = news;
                }
            }
            else
            {
                Console.WriteLine("There are no Player available. A new Player will be created..");
                Match news = new Match(); // استدعاء كونستركتور client
                matches.Add(news);
                this.match_id = news;
            }

        }
        public void SetGoals()
        {
            while (true)
            {
                int goals;
                WriteLine("Write the goles");
                goals = Convert.ToInt32(Console.ReadLine());
                if (goals < 0)
                    WriteLine("goles can't be less than zero");
                else
                {
                    this.goals = goals;
                    break;
                }
            }
        }
        public int GetGoals() { return goals; }

        public void SetAssists()
        {
            while (true)
            {
                int assists;
                WriteLine("Write the hom many times has he/she assists");
                assists = Convert.ToInt32(Console.ReadLine());
                if (assists < 0)
                    WriteLine("assists can't be less than zero");
                else
                {
                    this.assists = assists;
                    break;
                }
            }
        }
        public int GetAssists() { return assists; }

        public void SetYellowCards()
        {
            while (true)
            {
                int yellow;
                WriteLine("Write the hom many yellow cards he/she has");
                yellow = Convert.ToInt32(Console.ReadLine());
                if (yellow < 0)
                    WriteLine("yellow cards can't be less than zero");
                else
                {
                    this.yellowCards = yellow;
                    break;
                }
            }
        }
        public int GetYellowCards() { return yellowCards; }

        public void SetRedCards()
        {
            while (true)
            {
                int red;
                WriteLine("Write the hom many red cards he/she has");
                red = Convert.ToInt32(Console.ReadLine());
                if (red < 0)
                    WriteLine("red cards can't be less than zero");
                else
                {
                    this.redCards = red;
                    break;
                }
            }
        }
        public int GetRedCards() { return redCards; }


    }
}
