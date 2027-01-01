using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;

namespace blolok_club
{
    internal class Tournament:Base
    {
        private string Tournament_name;
        private string Tournament_season;
        private string Tournament_type;
        static int ID;
        int id;
        public Tournament(string tournament_name, string tournament_season, string tournament_type)
        {
            Tournament_name = tournament_name;
            Tournament_season = tournament_season;
            Tournament_type = tournament_type;
            ID++;
            id = ID;
        }

        public Tournament()
        {
            SetName();
            SetSeason();
            SetType();
            ID++;
            id = ID;
        }
        public int GetId() {  return id; }
        public void Display()
        {
            Console.WriteLine("----Tournament information----");
            Console.WriteLine($"ID :{GetId()}.");
            Console.WriteLine($"Name :{GetName()}.");
            Console.WriteLine($"season :{GetSeason()}.");
            Console.WriteLine($"type :{GetTypeValue()}.");
        }

        public void SetName()
        {
            while (true)
            {
                string name;
                WriteLine("Enter the Tournament name :");
                name = ReadLine();
                if (string.IsNullOrWhiteSpace(name))
                    WriteLine("The Tournament name can't be null");
                else
                {
                    this.Tournament_name = name;
                    break;
                }
            }
        }
        public string GetName() { return Tournament_name; }
        public void SetSeason()
        {
            while (true)
            {
                string name;
                WriteLine("Enter the Season name :");
                name = ReadLine();
                if (string.IsNullOrWhiteSpace(name))
                    WriteLine("The Season name can't be null");
                else
                {
                    this.Tournament_season = name;
                    break;
                }
            }
        }
        public string GetSeason() { return Tournament_season; }
        public void SetType()
        {
            while (true)
            {
                string name;
                WriteLine("Enter the type of Tournament :");
                name = ReadLine();
                if (string.IsNullOrWhiteSpace(name))
                    WriteLine("The Tournament type can't be null");
                else
                {
                    this.Tournament_type = name;
                    break;
                }
            }
        }
        public string GetTypeValue() { return Tournament_type; }
    }
}
