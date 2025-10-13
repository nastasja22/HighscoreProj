using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HighscoreProject.ConsoleApp
{
    public class Tournament
    {
        private int id;
        private string name;
        private DateTime start;
        //private List<Match> matches = new List<Match>(); ?brauche das überhaupt?

        public Tournament(string name, DateTime start)
        {
            this.name = name;
            this.start = start;
        }

        public string GetName()
        {
            return this.name;
        }

        public void SetName(string name)
        {
            this.name = name;
        }

        public void AddMatch(Match match)
        {
            //fertig ausprogrammieren
        }

        public List<Match> GetMatches() //??
        {
            return new List<Match>();
        }




    }
}
