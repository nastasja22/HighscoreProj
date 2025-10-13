using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HighscoreProject.ConsoleApp
{
    public class Team
    {

        private int id;
        private string name;
        private List<Player> players = new List<Player>();

        public Team(string name)
        {
            this.name = name;
        }


        public string GetName()
        {
            return name;
        }
        public void SetName(string name)
        {
            this.name = name;
        }

        public void AddPlayer(Player player)
        {
            this.players.Add(player);
        }

        public List<Player> GetPlayers()
        {
            return players;
        }

        public void PrintTeamRanking(Game g)
        {
            var highscores = new List<Highscore>();

            foreach (Player player in players)
            {
                highscores.AddRange(player.GetHighscores().Where(h => h.GetGame().GetTitle() == g.GetTitle()));
            }


        }
    }
}
