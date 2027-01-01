using System;
using System.Collections.Generic;
using System.Linq;
using static System.Console;

namespace blolok_club
{
    internal class Program
    {
        public static List<Player> players = new List<Player>();
        public static List<Coach> coaches = new List<Coach>();
        public static List<Employee> employees = new List<Employee>();
        public static List<Club> clubs = new List<Club>();
        public static List<PlayerStats> playerStats = new List<PlayerStats>();
        public static List<Stadium> stadiums = new List<Stadium>();
        public static List<Match> matches = new List<Match>();
        public static List<Tournament> tournaments = new List<Tournament>();
        public static List<ClubTournament> clubTournaments = new List<ClubTournament>();

        static int Main(string[] args)
        {
            Program.clubs.Add(new Club("Junior Club", "2014-2015", "Sana'a", "Junior"));
            Program.clubs.Add(new Club("Youth Club", "2010-2011", "Sana'a", "Youth"));
            Program.clubs.Add(new Club("E_L Club", "2005-2006", "Sana'a", "Elite"));

            Program.players.Add(new Player("Ahmed Al-Saedi", "Male", 9, "Yemeni", "100101", "ahmed1@club.com", 500, 1, "Forward", "2025-09-15", Program.clubs[0]));
            Program.players.Add(new Player("Ali Al-Hadrami", "Male", 10, "Yemeni", "100102", "ali2@club.com", 520, 2, "Midfielder", "2025-09-15", Program.clubs[0]));
            Program.players.Add(new Player("Omar Al-Ahmar", "Male", 11, "Yemeni", "100103", "omar3@club.com", 540, 3, "Defender", "2025-09-15", Program.clubs[0]));
            Program.players.Add(new Player("Yousef Al-Shami", "Male", 12, "Yemeni", "100104", "yousef4@club.com", 560, 4, "Goalkeeper", "2025-09-15", Program.clubs[0]));
            Program.players.Add(new Player("Hassan Al-Yemeni", "Male", 9, "Yemeni", "100105", "hassan5@club.com", 580, 5, "Forward", "2025-09-15", Program.clubs[0]));
            Program.players.Add(new Player("Mohammed Al-Kuwaiti", "Male", 10, "Yemeni", "100106", "mohammed6@club.com", 600, 6, "Midfielder", "2025-09-15", Program.clubs[0]));
            Program.players.Add(new Player("Khaled Al-Saedi", "Male", 11, "Yemeni", "100107", "khaled7@club.com", 620, 7, "Defender", "2025-09-15", Program.clubs[0]));
            Program.players.Add(new Player("Zaid Al-Hadrami", "Male", 12, "Yemeni", "100108", "zaid8@club.com", 640, 8, "Goalkeeper", "2025-09-15", Program.clubs[0]));
            Program.players.Add(new Player("Nabil Al-Ahmar", "Male", 9, "Yemeni", "100109", "nabil9@club.com", 660, 9, "Forward", "2025-09-15", Program.clubs[0]));
            Program.players.Add(new Player("Fahad Al-Shami", "Male", 10, "Yemeni", "100110", "fahad10@club.com", 680, 10, "Midfielder", "2025-09-15", Program.clubs[0]));
            Program.players.Add(new Player("Salim Al-Yemeni", "Male", 11, "Yemeni", "100111", "salim11@club.com", 700, 11, "Defender", "2025-09-15", Program.clubs[0]));
            Program.players.Add(new Player("Sami Al-Kuwaiti", "Male", 12, "Yemeni", "100112", "sami12@club.com", 720, 12, "Goalkeeper", "2025-09-15", Program.clubs[0]));
            Program.players.Add(new Player("Tariq Al-Saedi", "Male", 9, "Yemeni", "100113", "tariq13@club.com", 740, 13, "Forward", "2025-09-15", Program.clubs[0]));
            Program.players.Add(new Player("Rami Al-Hadrami", "Male", 10, "Yemeni", "100114", "rami14@club.com", 760, 14, "Midfielder", "2025-09-15", Program.clubs[0]));
            Program.players.Add(new Player("Adnan Al-Ahmar", "Male", 11, "Yemeni", "100115", "adnan15@club.com", 780, 15, "Defender", "2025-09-15", Program.clubs[0]));
            Program.players.Add(new Player("Faris Al-Shami", "Male", 12, "Yemeni", "100116", "faris16@club.com", 800, 16, "Goalkeeper", "2025-09-15", Program.clubs[0]));
            Program.players.Add(new Player("Majid Al-Yemeni", "Male", 9, "Yemeni", "100117", "majid17@club.com", 820, 17, "Forward", "2025-09-15", Program.clubs[0]));
            Program.players.Add(new Player("Othman Al-Kuwaiti", "Male", 10, "Yemeni", "100118", "othman18@club.com", 840, 18, "Midfielder", "2025-09-15", Program.clubs[0]));
            Program.players.Add(new Player("Bilal Al-Saedi", "Male", 11, "Yemeni", "100119", "bilal19@club.com", 860, 19, "Defender", "2025-09-15", Program.clubs[0]));
            Program.players.Add(new Player("Hamza Al-Hadrami", "Male", 12, "Yemeni", "100120", "hamza20@club.com", 880, 20, "Goalkeeper", "2025-09-15", Program.clubs[0]));
            Program.players.Add(new Player("Yazan Al-Ahmar", "Male", 9, "Yemeni", "100121", "yazan21@club.com", 900, 21, "Forward", "2025-09-15", Program.clubs[0]));
            Program.players.Add(new Player("Rayan Al-Shami", "Male", 10, "Yemeni", "100122", "rayan22@club.com", 920, 22, "Midfielder", "2025-09-15", Program.clubs[0]));

            Program.players.Add(new Player("Adel Al-Saedi", "Male", 13, "Yemeni", "200101", "adel1@club.com", 1200, 1, "Forward", "2025-09-15", Program.clubs[1]));
            Program.players.Add(new Player("Maher Al-Hadrami", "Male", 14, "Yemeni", "200102", "maher2@club.com", 1220, 2, "Midfielder", "2025-09-15", Program.clubs[1]));
            Program.players.Add(new Player("Samir Al-Ahmar", "Male", 15, "Yemeni", "200103", "samir3@club.com", 1240, 3, "Defender", "2025-09-15", Program.clubs[1]));
            Program.players.Add(new Player("Jamal Al-Shami", "Male", 16, "Yemeni", "200104", "jamal4@club.com", 1260, 4, "Goalkeeper", "2025-09-15", Program.clubs[1]));
            Program.players.Add(new Player("Nashwan Al-Yemeni", "Male", 13, "Yemeni", "200105", "nashwan5@club.com", 1280, 5, "Forward", "2025-09-15", Program.clubs[1]));
            Program.players.Add(new Player("Saeed Al-Kuwaiti", "Male", 14, "Yemeni", "200106", "saeed6@club.com", 1300, 6, "Midfielder", "2025-09-15", Program.clubs[1]));
            Program.players.Add(new Player("Abdulrahman Al-Saedi", "Male", 15, "Yemeni", "200107", "abdu7@club.com", 1320, 7, "Defender", "2025-09-15", Program.clubs[1]));
            Program.players.Add(new Player("Murad Al-Hadrami", "Male", 16, "Yemeni", "200108", "murad8@club.com", 1340, 8, "Goalkeeper", "2025-09-15", Program.clubs[1]));
            Program.players.Add(new Player("Ammar Al-Ahmar", "Male", 13, "Yemeni", "200109", "ammar9@club.com", 1360, 9, "Forward", "2025-09-15", Program.clubs[1]));
            Program.players.Add(new Player("Raed Al-Shami", "Male", 14, "Yemeni", "200110", "raed10@club.com", 1380, 10, "Midfielder", "2025-09-15", Program.clubs[1]));
            Program.players.Add(new Player("Zuhair Al-Yemeni", "Male", 15, "Yemeni", "200111", "zuhair11@club.com", 1400, 11, "Defender", "2025-09-15", Program.clubs[1]));
            Program.players.Add(new Player("Fadi Al-Kuwaiti", "Male", 16, "Yemeni", "200112", "fadi12@club.com", 1420, 12, "Goalkeeper", "2025-09-15", Program.clubs[1]));
            Program.players.Add(new Player("Bassam Al-Saedi", "Male", 13, "Yemeni", "200113", "bassam13@club.com", 1440, 13, "Forward", "2025-09-15", Program.clubs[1]));
            Program.players.Add(new Player("Omar Al-Hadrami", "Male", 14, "Yemeni", "200114", "omar14@club.com", 1460, 14, "Midfielder", "2025-09-15", Program.clubs[1]));
            Program.players.Add(new Player("Laith Al-Ahmar", "Male", 15, "Yemeni", "200115", "laith15@club.com", 1480, 15, "Defender", "2025-09-15", Program.clubs[1]));
            Program.players.Add(new Player("Haitham Al-Shami", "Male", 16, "Yemeni", "200116", "haitham16@club.com", 1500, 16, "Goalkeeper", "2025-09-15", Program.clubs[1]));
            Program.players.Add(new Player("Majed Al-Yemeni", "Male", 13, "Yemeni", "200117", "majid17@club.com", 1520, 17, "Forward", "2025-09-15", Program.clubs[1]));
            Program.players.Add(new Player("Ehab Al-Kuwaiti", "Male", 14, "Yemeni", "200118", "ehab18@club.com", 1540, 18, "Midfielder", "2025-09-15", Program.clubs[1]));
            Program.players.Add(new Player("Sultan Al-Saedi", "Male", 15, "Yemeni", "200119", "sultan19@club.com", 1560, 19, "Defender", "2025-09-15", Program.clubs[1]));
            Program.players.Add(new Player("Rashid Al-Hadrami", "Male", 16, "Yemeni", "200120", "rashid20@club.com", 1580, 20, "Goalkeeper", "2025-09-15", Program.clubs[1]));
            Program.players.Add(new Player("Mazin Al-Ahmar", "Male", 13, "Yemeni", "200121", "mazin21@club.com", 1600, 21, "Forward", "2025-09-15", Program.clubs[1]));
            Program.players.Add(new Player("Sharaf Al-Shami", "Male", 14, "Yemeni", "200122", "sharaf22@club.com", 1620, 22, "Midfielder", "2025-09-15", Program.clubs[1]));


            Program.players.Add(new Player("Manuel Neuer", "Male", 37, "German", "777100001", "neuer@email.com", 20000, 1, "Goalkeeper", "2020-03-01", Program.clubs[2]));
            Program.players.Add(new Player("Gianluigi Donnarumma", "Male", 25, "Italian", "777100002", "donnarumma@email.com", 18000, 12, "Goalkeeper", "2020-03-02", Program.clubs[2]));


            Program.players.Add(new Player("Virgil van Dijk", "Male", 33, "Dutch", "777100003", "vandijk@email.com", 25000, 4, "Defender", "2020-03-03", Program.clubs[2]));
            Program.players.Add(new Player("Sergio Ramos", "Male", 38, "Spanish", "777100004", "ramos@email.com", 24000, 5, "Defender", "2020-03-04", Program.clubs[2]));
            Program.players.Add(new Player("Leonardo Bonucci", "Male", 36, "Italian", "777100005", "bonucci@email.com", 22000, 19, "Defender", "2020-03-05", Program.clubs[2]));
            Program.players.Add(new Player("Raphaël Varane", "Male", 31, "French", "777100006", "varane@email.com", 23000, 2, "Defender", "2020-03-06", Program.clubs[2]));
            Program.players.Add(new Player("Jordi Alba", "Male", 35, "Spanish", "777100007", "alba@email.com", 21000, 18, "Defender", "2020-03-07", Program.clubs[2]));
            Program.players.Add(new Player("Andrew Robertson", "Male", 30, "Scottish", "777100008", "robertson@email.com", 21000, 26, "Defender", "2020-03-08", Program.clubs[2]));

            Program.players.Add(new Player("Luka Modrić", "Male", 39, "Croatian", "777100009", "modric@email.com", 28000, 10, "Midfielder", "2020-03-09", Program.clubs[2]));
            Program.players.Add(new Player("Kevin De Bruyne", "Male", 33, "Belgian", "777100010", "debruyne@email.com", 30000, 17, "Midfielder", "2020-03-10", Program.clubs[2]));
            Program.players.Add(new Player("Toni Kroos", "Male", 34, "German", "777100011", "kroos@email.com", 27000, 8, "Midfielder", "2020-03-11", Program.clubs[2]));
            Program.players.Add(new Player("Marco Verratti", "Male", 32, "Italian", "777100012", "verratti@email.com", 26000, 6, "Midfielder", "2020-03-12", Program.clubs[2]));
            Program.players.Add(new Player("Frenkie de Jong", "Male", 28, "Dutch", "777100013", "dejong@email.com", 26000, 21, "Midfielder", "2020-03-13", Program.clubs[2]));
            Program.players.Add(new Player("Martin Ødegaard", "Male", 27, "Norwegian", "777100014", "odegaard@email.com", 25000, 8, "Midfielder", "2020-03-14", Program.clubs[2]));
            Program.players.Add(new Player("Christian Eriksen", "Male", 33, "Danish", "777100015", "eriksen@email.com", 24000, 14, "Midfielder", "2020-03-15", Program.clubs[2]));
            Program.players.Add(new Player("Bruno Fernandes", "Male", 31, "Portuguese", "777100016", "fernandes@email.com", 28000, 18, "Midfielder", "2020-03-16", Program.clubs[2]));

            Program.players.Add(new Player("Robert Lewandowski", "Male", 36, "Polish", "777100017", "lewandowski@email.com", 30000, 9, "Forward", "2020-03-17", Program.clubs[2]));
            Program.players.Add(new Player("Harry Kane", "Male", 32, "English", "777100018", "kane@email.com", 30000, 10, "Forward", "2020-03-18", Program.clubs[2]));
            Program.players.Add(new Player("Erling Haaland", "Male", 25, "Norwegian", "777100019", "haaland@email.com", 30000, 9, "Forward", "2020-03-19", Program.clubs[2]));
            Program.players.Add(new Player("Kylian Mbappé", "Male", 27, "French", "777100020", "mbappe@email.com", 30000, 7, "Forward", "2020-03-20", Program.clubs[2]));
            Program.players.Add(new Player("Olivier Giroud", "Male", 38, "French", "777100021", "giroud@email.com", 20000, 18, "Forward", "2020-03-21", Program.clubs[2]));
            Program.players.Add(new Player("Álvaro Morata", "Male", 33, "Spanish", "777100022", "morata@email.com", 22000, 9, "Forward", "2020-03-22", Program.clubs[2]));


            MainMenu();
            return 0;
        }

        public static void MainMenu()
        {
            do
            {
                Clear();
                Console.WriteLine("*-*-*-*-*-| Welcome to the Blue Look Club Management System |-*-*-*-*-*");
                Console.WriteLine("1. Clubs Section");
                Console.WriteLine("2. Players Section");
                Console.WriteLine("3. Coaches Section");
                Console.WriteLine("4. Employees Section");
                Console.WriteLine("5. Stadiums Section");
                Console.WriteLine("6. Matches Section");
                Console.WriteLine("7. Players Statistics");
                Console.WriteLine("8. Tournaments Section");
                Console.WriteLine("9. Club Tournaments");
                Console.WriteLine("10. Exit");
                Console.Write("Enter your selection number: ");

                int choice;
                Base.check(out choice);

                switch (choice)
                {
                    case 1: ManageList(clubs, "Clubs"); break;
                    case 2: ManageList(players, "Players"); break;
                    case 3: ManageList(coaches, "Coaches"); break;
                    case 4: ManageList(employees, "Employees"); break;
                    case 5: ManageList(stadiums, "Stadiums"); break;
                    case 6: ManageList(matches, "Matches"); break;
                    case 7: ManageList(playerStats, "Player Statistics"); break;
                    case 8: ManageList(tournaments, "Tournaments"); break;
                    case 9: ManageList(clubTournaments, "Club Tournaments"); break;
                    case 10: return;
                    default:
                        Base.wrong();
                        break;
                }

            } while (true);
        }

        public static void ManageList<T>(List<T> list, string title) where T : new()
        {
            do
            {
                Clear();
                Console.WriteLine($"----- {title} Section -----");
                Console.WriteLine("1. Add");
                Console.WriteLine("2. Search");
                Console.WriteLine("3. Show All");
                Console.WriteLine("4. Remove");
                Console.WriteLine("5. Remove All");
                Console.WriteLine("6. Exit");
                Console.Write("Enter your selection number: ");

                int choice;
                Base.check(out choice);

                switch (choice)
                {
                    case 1: AddItem(list); break;
                    case 2: SearchItem(list); break;
                    case 3: ShowAll(list); break;
                    case 4: RemoveItem(list); break;
                    case 5:
                        list.Clear();
                        Console.WriteLine("All items have been removed!");
                        ReadKey();
                        break;
                    case 6: return;
                    default:
                        Base.wrong();
                        break;
                }
            } while (true);
        }

        public static void AddItem<T>(List<T> list) where T : new()
        {
            Clear();
            T item = new T();
            list.Add(item);
            Console.WriteLine("Item added successfully!");
            ReadKey();
        }

        public static void ShowAll<T>(List<T> list)
        {
            Clear();
            if (list.Count == 0)
            {
                Console.WriteLine("The list is empty!");
            }
            else
            {
                Console.WriteLine("All items:");
                for (int i = 0; i < list.Count; i++)
                {
                    Console.Write($"[{i}] ");
                    dynamic item = list[i]; 
                    item.Display();        
                }
            }
            ReadKey();
        }


        public static void RemoveItem<T>(List<T> list)
        {
            if (list.Count == 0)
            {
                Console.WriteLine("The list is empty!");
                ReadKey();
                return;
            }

            ShowAll(list);
            Console.Write("Enter the ID of the item to remove: ");
            int id;
            Base.check(out id);

            dynamic item = list.Find(x => x.GetId() == id);

            if (item != null)
            {
               list.Remove(item);
               Console.WriteLine("Item removed successfully!");
            }
            else
            {
               Console.WriteLine("Item not found!");
            }
            ReadKey();
        }

        public static void SearchItem<T>(List<T> list)
        {
            if (list.Count == 0)
            {
                Console.WriteLine("The list is empty!");
                ReadKey();
                return;
            }

            Console.Write("Enter the ID to search: ");
            int id;
            Base.check(out id);

            bool found = false;
            foreach (var obj in list)
            {
                dynamic item = obj;
                try
                {
                    if (item.GetId() == id)
                    {
                        item.Display();  
                        found = true;
                        break;
                    }
                }
                catch
                {
                   
                }
            }

            if (!found)
                Console.WriteLine("Item not found!");

            ReadKey();
        }

    }
}
