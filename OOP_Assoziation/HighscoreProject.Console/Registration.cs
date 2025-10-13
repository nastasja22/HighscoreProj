using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HighscoreProject.ConsoleApp
{
    public class Registration
    {
        private int id;
        private DateTime registeredAt;
        private Player player;
        private Tournament tournament;

        public Registration(DateTime registeredAt, Player player, Tournament tournament) //brauche ich da den ctor?
        {
            this.registeredAt = registeredAt;
            this.player = player;
            this.tournament = tournament;
        }
    }
}
