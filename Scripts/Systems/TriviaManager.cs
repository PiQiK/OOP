namespace app.Systems;

using System;
using System.Collections.Generic;
using System.Text.Json;
using Godot;
using app.Models;

public partial class TriviaManager : Node
{
    public static TriviaManager Instance { get; private set; }

    public event Action<TriviaData> OnTriviaStarted;
    public event Action<bool, string> OnTriviaAnswered;
    public event Action OnTriviaClosed;

    private readonly Dictionary<string, TriviaData> _triviaDatabase = new();
    private TriviaData _activeTrivia;

    public bool IsTriviaActive => _activeTrivia != null;

    public override void _Ready()
    {
        Instance = this;
        LoadTrivia("res://Data/trivia.json");
    }

    private void LoadTrivia(string filePath)
    {
        if (!Godot.FileAccess.FileExists(filePath))
        {
            GD.PushError($"Trivia data file not found at: {filePath}");
            return;
        }

        string json = Godot.FileAccess.GetFileAsString(filePath);
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var triviaList = JsonSerializer.Deserialize<List<TriviaData>>(json, options);

        if (triviaList == null) return;

        _triviaDatabase.Clear();
        foreach (var item in triviaList)
        {
            _triviaDatabase[item.Id] = item;
        }
    }

    public void StartTrivia(string triviaId)
    {
        if (!_triviaDatabase.TryGetValue(triviaId, out var trivia))
        {
            GD.PushWarning($"Trivia ID not found: {triviaId}");
            return;
        }

        _activeTrivia = trivia;
        OnTriviaStarted?.Invoke(_activeTrivia);
    }

    public void SubmitAnswer(int selectedIndex)
    {
        if (!IsTriviaActive) return;

        bool isCorrect = selectedIndex == _activeTrivia.CorrectIndex;

        if (isCorrect)
        {
            bool firstTime = ProgressionManager.Instance?.MarkTriviaAnswered(_activeTrivia.Id) ?? false;
            if (firstTime)
            {
                ProgressionManager.Instance?.AddXp(_activeTrivia.XpReward, "Correct Campus Trivia!");
            }
            TaskManager.Instance?.ReportProgress("trivia", _activeTrivia.Id);
        }

        string feedback = isCorrect
            ? $"Correct! {_activeTrivia.Explanation}"
            : $"Not quite. {_activeTrivia.Explanation}";

        OnTriviaAnswered?.Invoke(isCorrect, feedback);
    }

    public void CloseTrivia()
    {
        _activeTrivia = null;
        OnTriviaClosed?.Invoke();
    }
}