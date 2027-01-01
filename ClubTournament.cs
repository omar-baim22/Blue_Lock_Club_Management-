using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;
using static System.Reflection.Metadata.BlobBuilder;


namespace blolok_club
{
    internal class ClubTournament:Base
    {
        private static int ID = 0;
        private int id;
        private Club club_Id;
        private Tournament tournamentId;

        
        public int GetId()
        {
            return id;
        }

        public ClubTournament()
        {
            id = ++ID;
            setClubId(Program.clubs);
            setTournamentId(Program.tournaments);
        }

        public ClubTournament(Club club_Id, Tournament tournamentId)
        {
            id = ++ID;
            this.club_Id = club_Id;
            this.tournamentId = tournamentId;
        }

        public void Display()
        {
            WriteLine($"Clube ID :{club_Id}.");
            WriteLine($"Tournament Id :{tournamentId}.");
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
                        this.club_Id = foundClient;
                    }
                    else
                    {
                        Console.WriteLine("There are no clubs available. A new club will be created..");
                        Club newClub = new Club(); // استدعاء كونستركتور client
                        clubs.Add(newClub);
                        this.club_Id = newClub;
                    }
                }
                else
                {
                    Console.WriteLine("There are no clubs available. A new club will be created..");
                    Club newClub = new Club(); // استدعاء كونستركتور client
                    clubs.Add(newClub);
                    this.club_Id = newClub;
                }
            
        }
        public Club getClubId()
        {
            return this.club_Id;
        }
        public void setTournamentId(List<Tournament> tournaments)
        {
                         
            if (tournaments.Count > 0)
            {
                Console.WriteLine("Available clubs:");
                foreach (var c in tournaments)
                {
                    Console.WriteLine($"ID: {c.GetId()}, Name: {c.GetName()}");
                }

                WriteLine("Enter the  Tournament_Id  :");
                int selectedId; Base.check(out selectedId);

                // البحث عن العميل في القائمة
                var foundClient = tournaments.Find(c => c.GetId() == selectedId);

                if (foundClient != null)
                {
                    this.tournamentId = foundClient;
                }
                else
                {
                    Console.WriteLine("There are no  Tournaments available. A new  Tournament will be created..");
                    Tournament newt = new Tournament(); // استدعاء كونستركتور client
                    tournaments.Add(newt);
                    this.tournamentId = newt;
                }
            }
            else
            {
                Console.WriteLine("There are no  Tournaments available. A new  Tournament will be created..");
                Tournament newt = new Tournament(); // استدعاء كونستركتور client
                tournaments.Add(newt);
                this.tournamentId = newt;
            }
        }
        public Tournament getTournamentId()
        {
            return this.tournamentId;
        }
    }
}
