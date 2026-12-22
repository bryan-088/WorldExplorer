using WorldExplorer.Models;
using WorldExplorer.Services;

namespace WorldExplorer;

public partial class QuizPage : ContentPage
{
    List<Country> pool = new();
    Question question = new();
    int number;
    int score;
    int total;
    int choiceCount;

    public QuizPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        ShowStats();
    }

    async void OnNextClicked(object? sender, EventArgs e)
    {
        // number is 0 before the first game
        if (number == 0 || number > total)
        {
            try
            {
                var all = await CountryService.GetCountriesAsync();
                string difficulty = AppSettings.Difficulty;
                total = AppSettings.QuestionCount;
                choiceCount = difficulty == "Easy" ? 3 : 4;
                pool = difficulty switch
                {
                    "Easy" => all.Where(c => c.Sovereign && c.Population > 5_000_000).ToList(),
                    "Hard" => all,
                    _ => all.Where(c => c.Sovereign).ToList()
                };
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

        ResultsService.Add(new QuizResult { Date = DateTime.Now, Score = score, Total = total });
        ShowStats();
    }

    void ShowStats()
    {
        var results = ResultsService.Load();
        if (results.Count == 0)
        {
            StatsLabel.Text = "No games played yet.";
            return;
        }

        var recent = results.OrderByDescending(r => r.Date).Take(5)
            .Select(r => $"{r.Date:dd MMM HH:mm}   {r.Score}/{r.Total}");

        StatsLabel.Text =
            $"Games played: {results.Count}\n" +
            $"Best score: {results.Max(r => r.Percent):F0}%\n" +
            $"Average score: {results.Average(r => r.Percent):F0}%\n\n" +
            "Recent results:\n" + string.Join("\n", recent);
    }
}
