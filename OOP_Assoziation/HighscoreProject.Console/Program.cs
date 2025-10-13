using System;

namespace HighscoreProject.ConsoleApp
{
    internal class Program
    {
        public static List<Game> games = new List<Game>();

        static void Main(string[] args)
        {
            Player player1 = new Player("Trevor", "Dans", "trevordans", "trevor.dans@gmail.com");
            Player player2 = new Player("Sarah", "Connor", "sarahconnor", "sarah.conn@gmail.com");
            Player player3 = new Player("Noah", "Connor", "noahconnor", "noah.conn@gmail.com");
            Player player4 = new Player("Lea", "Bauer", "leabauer", "lea.bau@gmail.com");
            Player player5 = new Player("Maya", "Lone", "mayalone", "maya.lone@gmail.com");
            Player player6 = new Player("Paul", "Haus", "paulhaus", "paul.haus@gmail.com");

            Game game1 = new Game("The Last of Us", "Action-Adventure", "Naughty Dog", new DateTime(2013, 6, 14));
            Game game2 = new Game("God of War", "Action", "Santa Monica Studio", new DateTime(2018, 4, 20));
            Game game3 = new Game("Cyberpunk 2077", "RPG", "CD Projekt Red", new DateTime(2020, 12, 10));

            Highscore highscore1 = new Highscore(9750, game1, player1, DateTime.Now);
            Highscore highscore7 = new Highscore(9500, game1, player1, DateTime.Now);
            Highscore highscore8 = new Highscore(2323, game1, player1, DateTime.Now);
            Highscore highscore9 = new Highscore(1231, game1, player1, DateTime.Now);
            Highscore highscore4 = new Highscore(8800, game1, player2, DateTime.Now);
            Highscore highscore2 = new Highscore(8700, game2, player1, DateTime.Now);
            Highscore highscore5 = new Highscore(9900, game2, player2, DateTime.Now);
            Highscore highscore3 = new Highscore(9200, game3, player1, DateTime.Now);
            Highscore highscore6 = new Highscore(7600, game3, player2, DateTime.Now);

            player1.AddHighscore(highscore1);
            player1.AddHighscore(highscore7);
            player1.AddHighscore(highscore8);
            player1.AddHighscore(highscore9);
            player1.AddHighscore(highscore2);
            player1.AddHighscore(highscore3);
            player2.AddHighscore(highscore4);
            player2.AddHighscore(highscore5);
            player2.AddHighscore(highscore6);

            player1.PrintAllHighscores();
            player2.PrintAllHighscores();

            player1.PrintGameHighscores(game1);

            game1.AddHighscore(highscore1);
            game1.AddHighscore(highscore7);
            game1.AddHighscore(highscore8);
            game1.AddHighscore(highscore9);
            game1.AddHighscore(highscore4);

            game2.AddHighscore(highscore5);
            game2.AddHighscore(highscore2);

            game3.AddHighscore(highscore3);
            game3.AddHighscore(highscore6);


            // Add games to the list
            games.Add(game1);
            games.Add(game2);
            games.Add(game3);

            PrintRanking(game1);

            Team team1 = new Team("water");
            Team team2 = new Team("fire");

            team1.AddPlayer(player1);
            team1.AddPlayer(player2);
            team1.AddPlayer(player3);

            team2.AddPlayer(player4);
            team2.AddPlayer(player5);
            team2.AddPlayer(player6);

            Console.WriteLine("Team 1:");
            team1.GetPlayers().ForEach(p => Console.WriteLine(p.GetUsername()));

            Console.WriteLine("Team 2:");
            team2.GetPlayers().ForEach(p => Console.WriteLine(p.GetUsername()));

            PrintTeamRanking(game1, team1);
        }

        public static void PrintRanking(Game g)
        {
            foreach (var game in games)
            {
                if (game.GetTitle() == g.GetTitle())
                {
                    Console.WriteLine($"Top 3 highscores for {game.GetTitle()}:");
                    var topScores = game.GetHighscores().OrderByDescending(h => h.GetScore()).Take(3).ToList();
                    for (int i = 0; i < topScores.Count; i++)
                    {
                        var hs = topScores[i];
                        Console.WriteLine($"{i + 1}. {hs.GetPlayer().GetUsername()} - {hs.GetScore()} points on {hs.GetDate()}");
                    }
                }
            }
        }

        public static void PrintTeamRanking(Game g, Team team)
        {
            // Dictionary: Spielername -> Gesamtscore für das Spiel
            var playerScores = new Dictionary<string, int>();

            foreach (var player in team.GetPlayers())
            {
                // Alle Highscores des Spielers für das gewünschte Spiel aufsummieren
                int sum = player.GetHighscores()
                                .Where(h => h.GetGame().GetTitle() == g.GetTitle())
                                .Sum(h => h.GetScore());

                playerScores[player.GetUsername()] = sum;
            }

            // Nach Score absteigend sortieren
            var sorted = playerScores.OrderByDescending(kvp => kvp.Value);

            Console.WriteLine($"Team-Ranking für '{team.GetName()}' im Spiel '{g.GetTitle()}':");
            int rank = 1;
            foreach (var kvp in sorted)
            {
                Console.WriteLine($"{rank}. {kvp.Key} - {kvp.Value} Punkte");
                rank++;
            }
        }
    }
}
