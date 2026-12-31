using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;

namespace blolok_club
{
    internal class Club:Base
    {
        static int ID;
        int id;
        private string name_club;
        private string foundedDate;
        private string club_city;
        private string club_category;

        public Club()
        {
            SetName();
            SetFoundedDate();
            SetCity();
            ID++;
            id=ID;

        }

        public Club(string name_club, string foundedDate, string club_city, string club_category)
        {
            this.name_club = name_club;
            this.foundedDate = foundedDate;
            this.club_city = club_city;
            this.club_category = club_category;
            ID++;
            id = ID;
        }
        public int GetId()
        {
            return id;
        }

        public void Display()
        {
            Console.WriteLine("----club informtion----");
            WriteLine($"Clube ID :{id}.");
            WriteLine($"Clube name :{name_club}.");
            WriteLine($"Founded Date :{foundedDate}.");
            WriteLine($"City :{club_city}.");
            WriteLine($"Club category :{club_category}.");
        }
        public void SetName()
        {
            string name;
            while (true)
            {

                WriteLine("Enter club name :");
                name = ReadLine();
                if (string.IsNullOrWhiteSpace(name))
                    WriteLine("The Clube name can't be null");
                else
                {
                    this.name_club = name;
                    break;
                }
            }
        }
        public string GetName() { return name_club; }
    
        public void SetFoundedDate( )
        {
            Console.Write("Enter the club foundedDate:");
            foundedDate = ReadLine();
        }

        public string GetFoundedDate()
        {
            return foundedDate;
        }

        public void SetCity()
        {
            string city;
            while (true)
            {
               
                Console.WriteLine("Enter the the city name");
                city = ReadLine();
                if (string.IsNullOrWhiteSpace(city))
                    WriteLine("We need the city name");
                else
                {
                    this.club_city = city;
                    break;
                }

            }
        }

        public string GetCity()
        {
            return club_city ?? "is not  exite";
        }

        public void SetCategory()
        {
            string category;
            while (true)
            {
                Console.WriteLine("Enter the the category ");
                category = ReadLine();
                if (string.IsNullOrWhiteSpace(category))
                    WriteLine("We need the club category");
                else
                {
                    this.club_category = category;
                    break;
                }
            }
        }

        public string GetCategory()
        {
            return club_category ?? "Is not exited";
        }

    }
}
