using WorldExplorer.Models;
using WorldExplorer.Services;

namespace WorldExplorer;

public partial class QuizPage : ContentPage
{
    List<Country> pool = new();
    Question question = new();
    int number;
    int score;
    int total = 10;
    int choiceCount = 4;

    public QuizPage()
    {
        InitializeComponent();
    }

    async void OnNextClicked(object? sender, EventArgs e)
    {
        // number is 0 before the first game
        if (number == 0 || number > total)
        {
            try
            {
                var all = await CountryService.GetCountriesAsync();
                pool = all.Where(c => c.Sovereign).ToList();
            }
            catch (Exception)
            {
                FeedbackLabel.Text = "Could not load countries.";
                return;
            }
            number = 1;
            score = 0;
        }

        if (pool.Count == 0)
            return;

        ShowQuestion();
    }

    void ShowQuestion()
    {
        question = QuizGenerator.Create(pool, choiceCount);
        ScoreLabel.Text = $"Question {number} of {total}   Score: {score}";
        QuestionLabel.Text = question.Text;
        FlagImage.Source = question.FlagUrl;
        FlagImage.IsVisible = question.FlagUrl != null;
        FeedbackLabel.Text = "";
        NextButton.IsVisible = false;

        ChoicesLayout.Clear();
        foreach (string choice in question.Choices)
        {
            var button = new Button { Text = choice };
            button.Clicked += OnChoiceClicked;
            ChoicesLayout.Add(button);
        }
    }

    void OnChoiceClicked(object? sender, EventArgs e)
    {
        if (sender is not Button clicked)
            return;

        foreach (var button in ChoicesLayout.Children.OfType<Button>())
            button.IsEnabled = false;

        if (clicked.Text == question.Answer)
        {
            score++;
            FeedbackLabel.Text = "Correct!";
        }
        else
        {
            FeedbackLabel.Text = $"Wrong. The answer is {question.Answer}.";
        }

        ScoreLabel.Text = $"Question {number} of {total}   Score: {score}";
        number++;
        NextButton.IsVisible = true;
        NextButton.Text = "Next question";

        if (number > total)
            FinishQuiz();
    }

    void FinishQuiz()
    {
        FeedbackLabel.Text += $"\nFinished! You scored {score} out of {total}.";
        NextButton.Text = "Play again";
    }
}
