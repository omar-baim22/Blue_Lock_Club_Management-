using blolok_club;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Console;
using static System.Reflection.Metadata.BlobBuilder;

namespace blolok_club
{
    internal class Match:Base
    {
        static int ID;
        int id;
         string MatchDate;
         string Result;
         Club Host_club;
         Club Opposing_club;
         Stadium Stadium_id;

        public Match()
        {
            setMatchDate();
            setResult();
            setHost_club(Program.clubs);
            setOpposing_club(Program.clubs);
            setStadium(Program.stadiums);
            ID++;
            id = ID;
        }

        public Match(string matchDate, string result, Club host_club, Club opposing_club, Stadium stadium_id)
        {
            MatchDate = matchDate;
            Result = result;
            Host_club = host_club;
            Opposing_club = opposing_club;
            Stadium_id = stadium_id; ID++;
            id = ID;
        }
        public int GetId() {  return id; }
        public void setMatchDate()
        {
            Console.Write("Enter the Match Date:");
            MatchDate = ReadLine();
        }
        public void Display()
        {
            Console.WriteLine($"-----The match's information-----");
            Console.WriteLine($"Match ID:{GetId()}.");
            Console.WriteLine($"Match date:{MatchDate}.");
            Console.WriteLine($"Result:{Result} .");
            Console.WriteLine($"Host club:{Host_club.GetName()} .");
            Console.WriteLine($"Opposing club:{Opposing_club.GetName()} .");
            Console.WriteLine($"Stadium id:{Stadium_id.GetId()} .");

        }
        public string getMatchDate()
        {

            return MatchDate;
        }

        public void setResult()
        {
            Console.WriteLine("Enter the result of mathe:");

        }

        public string getResult()
        {
            return Result;
        }
        public void setHost_club(List<Club> clubs)
        {




            if (clubs.Count > 0)
            {
                Console.WriteLine("Available clubs:");
                foreach (var c in clubs)
                {
                    Console.WriteLine($"ID: {c.GetId()}, Name: {c.GetName()}");
                }

                WriteLine("Enter the Host_club ID :");
                int selectedId = int.Parse(Console.ReadLine());

                // البحث عن العميل في القائمة
                var foundClient = clubs.Find(c => c.GetId() == selectedId);

                if (foundClient != null)
                {
                    this.Host_club = foundClient;
                }
                else
                {
                    Console.WriteLine("There are no clubs available. A new club will be created..");
                    Club newClub = new Club(); // استدعاء كونستركتور client
                    clubs.Add(newClub);
                    this.Host_club = newClub;
                }
            }
            else
            {
                Console.WriteLine("There are no clubs available. A new club will be created..");
                Club newClub = new Club(); // استدعاء كونستركتور client
                clubs.Add(newClub);
                this.Host_club = newClub;
            }

        }
        public void setOpposing_club(List<Club> clubs)
        {




            if (clubs.Count > 0)
            {
                Console.WriteLine("Available clubs:");
                foreach (var c in clubs)
                {
                    Console.WriteLine($"ID: {c.GetId()}, Name: {c.GetName()}");
                }

                WriteLine("Enter the Opposing_club ID :");
                int selectedId = int.Parse(Console.ReadLine());

                // البحث عن العميل في القائمة
                var foundClient = clubs.Find(c => c.GetId() == selectedId);

                if (foundClient != null)
                {
                    this.Opposing_club = foundClient;
                }
                else
                {
                    Console.WriteLine("There are no clubs available. A new club will be created..");
                    Club newClub = new Club(); // استدعاء كونستركتور client
                    clubs.Add(newClub);
                    this.Opposing_club = newClub;
                }
            }
            else
            {
                Console.WriteLine("There are no clubs available. A new club will be created..");
                Club newClub = new Club(); // استدعاء كونستركتور client
                clubs.Add(newClub);
                this.Opposing_club = newClub;
            }

        }

        public void setStadium(List<Stadium> stadia)
        {




            if (stadia.Count > 0)
            {
                Console.WriteLine("Available clubs:");
                foreach (var c in stadia)
                {
                    Console.WriteLine($"ID: {c.GetId()}, Name: {c.getName()}");
                }

                WriteLine("Enter the Stadium ID :");
                int selectedId = int.Parse(Console.ReadLine());

                // البحث عن العميل في القائمة
                var foundClient = stadia.Find(c => c.GetId() == selectedId);

                if (foundClient != null)
                {
                    this.Stadium_id = foundClient;
                }
                else
                {
                    Console.WriteLine("There are no Stadium available. A new Stadium will be created..");
                    Stadium news = new Stadium(); // استدعاء كونستركتور client
                    stadia.Add(news);
                    this.Stadium_id = news;
                }
            }
            else
            {
                Console.WriteLine("There are no Stadium available. A new Stadium will be created..");
                Stadium news = new Stadium(); // استدعاء كونستركتور client
                stadia.Add(news);
                this.Stadium_id = news;
            }

        }
    }
}
