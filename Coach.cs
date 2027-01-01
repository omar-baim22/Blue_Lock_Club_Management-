using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;
namespace blolok_club
{
    internal class Coach : Person
    {
        static int ID;
        int id;

        string Specialty;
    Club Club_Id;

        public Coach(string fullName, string gender, int age, string nationality, string phone, string email, float salary,string specialty, Club club_Id)
        {
            setdata(fullName, gender, age, nationality, phone, email, salary);
            Specialty = specialty;
            Club_Id = club_Id;
            ID++;
            id = ID;
        }
        public Coach()
        {
            setdata("coach");
            setSpecialty();
            setClubId(Program.clubs);
            ID++;
            id = ID;
        }
        public int GetId()
        {
            return id;
        }
        public void Display()
        {
            Display("coach");
            Console.WriteLine($"ID :{id}.");
            Console.WriteLine($"Specialty :{Specialty}.");
            Console.WriteLine($"Club_Id :{Club_Id.GetId()}.");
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

                var foundClient = clubs.Find(c => c.GetId() == selectedId);

                if (foundClient != null)
                {
                    this.Club_Id = foundClient;
                }
                else
                {
                    Console.WriteLine("There are no clubs available. A new club will be created..");
                    Club newClub = new Club();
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
        public void setSpecialty()
        {
            Console.WriteLine("Enter the coach's specialty : ");
            Specialty = ReadLine();
        }
    public string getSpecialty() { return Specialty; }
    }

}
