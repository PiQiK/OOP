namespace app.Models;

using System.Collections.Generic;

public class TriviaData
{
    public string Id { get; set; } = string.Empty;
    public string Question { get; set; } = string.Empty;
    public List<string> Options { get; set; } = new();
    public int CorrectIndex { get; set; } = 0;
    public string Explanation { get; set; } = string.Empty;
    public int XpReward { get; set; } = 100;
}