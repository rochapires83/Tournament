// Data/Player.cs
using System;

namespace Tournament.Data
{
    public class Player
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string? Name { get; set; }
        public int Score { get; set; } = 0;

        // Rela��o: O jogador pertence a um torneio
        public int TournamentId { get; set; }

        public Player(string name)
        {
            Name = name;
        }
    
    }
}