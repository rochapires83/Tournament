// Data/TournamentService.cs
using System;
using System.Collections.Generic;
using System.Linq;

namespace Tournament.Data 
{
	public class TournamentService
	{
		// Esta lista guardar� todos os jogadores cadastrados
		public List<Player> Players { get; private set; } = new List<Player>();

		// Esta lista guardar� os pares sorteados
		public List<(Player, Player)> CurrentMatches { get; private set; } = new List<(Player, Player)>();

		public TournamentService()
		{
		}

		// Adiciona um novo jogador, respeitando o limite de 16
		public bool AddPlayer(string name)
		{
			if (Players.Count >= 16 || string.IsNullOrWhiteSpace(name))
			{
				//|| Players.Any(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
				return false; // Falha (limite atingido, nome vazio ou nome duplicado)
			}

			Players.Add(new Player(name));
			
			return true; // Sucesso
		}

		// Gera os pares aleat�rios
		public void GenerateMatches()
		{
			CurrentMatches.Clear();

			// Embaralha a lista de jogadores
			var random = new Random();
			var shuffledPlayers = Players.OrderBy(p => random.Next()).ToList();

			// Cria os pares
			for (int i = 0; i < shuffledPlayers.Count; i += 2)
			{
				if (i + 1 < shuffledPlayers.Count)
				{
					CurrentMatches.Add((shuffledPlayers[i], shuffledPlayers[i + 1]));
				}
				// Se o n�mero de jogadores for �mpar, o �ltimo jogador fica de fora nesta rodada
			}
		}

		// Registra o resultado de uma partida
		public void RecordMatchResult(Player playerA, Player playerB, MatchResult result)
		{
			switch (result)
			{
				case MatchResult.PlayerAWins:
					playerA.Score += 3;
					playerB.Score += 0; // Ou -3, veja a observa��o abaixo
					break;
				case MatchResult.PlayerBWins:
					playerB.Score += 3;
					playerA.Score += 0; // Ou -3, veja a observa��o abaixo
					break;
				case MatchResult.Draw:
					playerA.Score += 1;
					playerB.Score += 1;
					break;
			}
		}

		// Enum auxiliar para os resultados
		public enum MatchResult
		{
			PlayerAWins,
			PlayerBWins,
			Draw
		}
	}
}

