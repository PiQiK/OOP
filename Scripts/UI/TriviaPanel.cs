namespace app.UI;

using System.Collections.Generic;
using Godot;
using app.Models;
using app.Systems;

public partial class TriviaPanel : CanvasLayer
{
    private PanelContainer _panel;
    private Label _questionLabel;
    private Label _feedbackLabel;
    private Button _closeButton;
    private readonly List<Button> _optionButtons = new();

    public override void _Ready()
    {
        _panel = GetNode<PanelContainer>("PanelContainer");
        _questionLabel = GetNode<Label>("PanelContainer/MarginContainer/VBoxContainer/QuestionLabel");
        _feedbackLabel = GetNode<Label>("PanelContainer/MarginContainer/VBoxContainer/FeedbackLabel");
        _closeButton = GetNode<Button>("PanelContainer/MarginContainer/VBoxContainer/CloseButton");

        var optionsBox = GetNode<VBoxContainer>("PanelContainer/MarginContainer/VBoxContainer/OptionsBox");
        for (int i = 0; i < optionsBox.GetChildCount(); i++)
        {
            if (optionsBox.GetChild(i) is Button btn)
            {
                int optionIndex = i;
                btn.Pressed += () => TriviaManager.Instance?.SubmitAnswer(optionIndex);
                _optionButtons.Add(btn);
            }
        }

        _closeButton.Pressed += () => TriviaManager.Instance?.CloseTrivia();
        _panel.Visible = false;

        if (TriviaManager.Instance != null)
        {
            TriviaManager.Instance.OnTriviaStarted += ShowTrivia;
            TriviaManager.Instance.OnTriviaAnswered += ShowFeedback;
            TriviaManager.Instance.OnTriviaClosed += HideTrivia;
        }
    }

    public override void _ExitTree()
    {
        if (TriviaManager.Instance != null)
        {
            TriviaManager.Instance.OnTriviaStarted -= ShowTrivia;
            TriviaManager.Instance.OnTriviaAnswered -= ShowFeedback;
            TriviaManager.Instance.OnTriviaClosed -= HideTrivia;
        }
    }

    private void ShowTrivia(TriviaData trivia)
    {
        _questionLabel.Text = trivia.Question;
        _feedbackLabel.Text = string.Empty;
        _closeButton.Visible = false;

        for (int i = 0; i < _optionButtons.Count; i++)
        {
            if (i < trivia.Options.Count)
            {
                _optionButtons[i].Text = trivia.Options[i];
                _optionButtons[i].Disabled = false;
                _optionButtons[i].Visible = true;
            }
            else
            {
                _optionButtons[i].Visible = false;
            }
        }

        _panel.Visible = true;
    }

    private void ShowFeedback(bool isCorrect, string feedback)
    {
        foreach (var btn in _optionButtons)
        {
            btn.Disabled = true;
        }

        _feedbackLabel.Text = feedback;
        _closeButton.Visible = true;
    }

    private void HideTrivia()
    {
        _panel.Visible = false;
    }
}