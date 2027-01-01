using blolok_club;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Console;

namespace blolok_club
{
    internal class Stadium:Base
    {
        //***************************************************************
        static int ID;
        int id;
        private string Stadium_name;
        private string city;
        private string Stadium_location;
        private Club Club_Id;
        //****************************************************************



       
        public void Display()
        {
            Console.WriteLine("----Stadium information----");
            Console.WriteLine($"ID :{GetId()}.");
            Console.WriteLine($"Name :{Stadium_name}.");
            Console.WriteLine($"Location :{Stadium_location}.");
            Console.WriteLine($"Club Id :{Club_Id.GetId()}.");
        }
        public int GetId()
        { return id; }
        public Stadium()
        {
            setName();
            setCity();
            setLocation();
            setClubId(Program.clubs); ID++;
            id = ID;

        }
        public Stadium(string stadium_name, string city, string stadium_location, Club club_Id)
        {
            Stadium_name = stadium_name;
            this.city = city;
            Stadium_location = stadium_location;
            Club_Id = club_Id; ID++;
            id = ID;
        }

        public void setClubId(List<Club> clubs)
        {




            if (clubs.Count > 0)
            {
                Console.WriteLine("Available clubs:");
                foreach (var c in clubs)
                {
                    Console.WriteLine($"ID: {c.GetId()}, Name: {c.GetName()}");
                }

                WriteLine("Enter the Club ID :");
                int selectedId; Base.check(out selectedId);

                // البحث عن العميل في القائمة
                var foundClient = clubs.Find(c => c.GetId() == selectedId);

                if (foundClient != null)
                {
                    this.Club_Id = foundClient;
                }
                else
                {
                    Console.WriteLine("There are no clubs available. A new club will be created..");
                    Club newClub = new Club(); // استدعاء كونستركتور client
                    clubs.Add(newClub);
                    this.Club_Id = newClub;
                }
            }
            else
            {
                Console.WriteLine("There are no clubs available. A new club will be created..");
                Club newClub = new Club(); // استدعاء كونستركتور client
                clubs.Add(newClub);
                this.Club_Id = newClub;
            }

        }
       
        public void setName()
        {
            while (true)
            {
                string name;
                WriteLine("Enter the Stadium name :");
                name = ReadLine();
                if (string.IsNullOrWhiteSpace(name))
                    WriteLine("The Stadium name can't be null");
                else
                {
                    this.Stadium_name = name;
                    break;
                }
            }
        }

        public string getName()
        {
            return this.Stadium_name;
        }
        public void setCity()
        {
            while (true)
            {
                string name;
                WriteLine("Enter the city name :");
                name = ReadLine();
                if (string.IsNullOrWhiteSpace(name))
                    WriteLine("The City name can't be null");
                else
                {
                    this.city = name;
                    break;
                }
            }
        }
        public string getCity()
        {
            return this.city;
        }
        public void setLocation()
        {
            while (true)
            {
                string name;
                WriteLine("Enter the location name :");
                name = ReadLine();
                if (string.IsNullOrWhiteSpace(name))
                    WriteLine("The location name can't be null");
                else
                {
                    this.Stadium_location = name;
                    break;
                }
            }
        }
        public string getLocation()
        {
            return this.Stadium_location;
        }
    }
}
