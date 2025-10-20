// Data/Player.cs
using System;
public class Player
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; }
    public int Score { get; set; } = 0;

    // Relação: O jogador pertence a um torneio
    public int TournamentId { get; set; }
    public TournamentService Tournament { get; set; }
}