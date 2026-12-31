using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;
namespace blolok_club
{
    

    internal class Player : Person
    {
        static int ID;
        int id;
        int Shirt_number;
        string Position;
        string JoinDate;
        Club Club_Id;

        public Player(string fullName, string gender, int age, string nationality, string phone, string email, float salary, int shirt_number,string position,string joinDate, Club club_Id)
        {
            setdata(fullName, gender, age, nationality, phone, email, salary);
            Shirt_number = shirt_number;
            Position = position;
            JoinDate = joinDate;
            Club_Id = club_Id;
            ID++;
            id = ID;
        }
        public Player()
        {
            setdata("player");
            setShirt_number();
            setPosition();
            setJoinDate();
            setClubId(Program.clubs);
            ID++;
            id = ID;
        }

        
        public  void Display()
        {
            Display("player");

            Console.WriteLine($"Shirt number :{Shirt_number}.");
            Console.WriteLine($"ID :{id}.");
            Console.WriteLine($"Position :{Position}.");
            Console.WriteLine($"JoinDate :{JoinDate}.");
            Console.WriteLine($"Club Id :{Club_Id.GetId()}.");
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

        public int GetId() { return id; }
        public void setShirt_number()
        {
            while (true)
            {
                Console.WriteLine("Enter the player's Shirt number:");
                check(out Shirt_number);
                if (Shirt_number >= 1) break;
                wrong();
            }
            
        }
        public int getShirt_number() { return Shirt_number; }

        public void setPosition()
        {
            Console.WriteLine("Enter the player's position:");
            Position = ReadLine() ;
        }
        public string getPosition() { return Position; }

        public void setJoinDate()
        {
            JoinDate = ReadLine(); ;
        }
        public string getJoinDate() { return JoinDate; }
    }

}
