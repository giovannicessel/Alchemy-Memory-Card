using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace MemoryGame;

public class PlayerScore
{
    public string PlayerName { get; set; } = "";
    public int Score { get; set; }
    public int TimeSeconds { get; set; }
    public DateTime AchievedAt { get; set; }
}

public static class LeaderboardManager
{
    private static readonly string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ranking.json");

    public static List<PlayerScore> GetTopScores()
    {
        if (!File.Exists(filePath))
            return new List<PlayerScore>();

        try
        {
            string json = File.ReadAllText(filePath);
            var list = JsonSerializer.Deserialize<List<PlayerScore>>(json);
            return list ?? new List<PlayerScore>();
        }
        catch
        {
            return new List<PlayerScore>();
        }
    }

    public static void SaveScore(string playerName, int score, int timeSeconds)
    {
        var scores = GetTopScores();

        scores.Add(new PlayerScore
        {
            PlayerName = playerName,
            Score = score,
            TimeSeconds = timeSeconds,
            AchievedAt = DateTime.Now
        });

        // Ordenação e Desempate:
        // 1. Maior Score (Decrescente)
        // 2. Menor Tempo (Crescente)
        // 3. Mais Antigo primeiro (Crescente)
        var top10 = scores
            .OrderByDescending(s => s.Score)
            .ThenBy(s => s.TimeSeconds)
            .ThenBy(s => s.AchievedAt)
            .Take(10)
            .ToList();

        try
        {
            string json = JsonSerializer.Serialize(top10, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show("Erro ao salvar o ranking: " + ex.Message);
        }
    }
}
