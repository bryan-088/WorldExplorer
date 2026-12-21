using WorldExplorer.Models;

namespace WorldExplorer.Services;

public static class QuizGenerator
{
    // Makes one random question of one of six types
    public static Question Create(List<Country> pool, int choiceCount)
    {
        var random = Random.Shared;
        int type = random.Next(6);

        // Some types need data that not every country has
        var usable = pool.Where(c => type switch
        {
            0 => c.FlagUrl != null,
            1 => c.Capital.Count > 0,
            2 => c.Population > 0,
            3 => c.Area > 0,
            5 => c.Currencies.Count > 0,
            _ => true
        }).OrderBy(_ => random.Next()).ToList();

        Country country = usable[0];
        var question = new Question();
        var wrong = new List<string>();

        switch (type)
        {
            case 0:
                question.Text = "Which country has this flag?";
                question.FlagUrl = country.FlagUrl;
                question.Answer = country.DisplayName;
                wrong = usable.Skip(1).Select(c => c.DisplayName).ToList();
                break;
            case 1:
                question.Text = $"What is the capital of {country.DisplayName}?";
                question.Answer = country.Capital[0];
                wrong = usable.Skip(1).Select(c => c.Capital[0])
                              .Where(x => !country.Capital.Contains(x)).ToList();
                break;
            case 2:
            case 3:
                var options = usable.Take(choiceCount).ToList();
                var biggest = type == 2
                    ? options.MaxBy(c => c.Population)!
                    : options.MaxBy(c => c.Area)!;
                question.Text = type == 2
                    ? "Which of these has the largest population?"
                    : "Which of these has the largest area?";
                question.Answer = biggest.DisplayName;
                wrong = options.Where(c => c != biggest).Select(c => c.DisplayName).ToList();
                break;
            case 4:
                question.Text = $"Which region is {country.DisplayName} in?";
                question.Answer = country.Region;
                wrong = pool.Select(c => c.Region).Where(r => r != country.Region)
                            .OrderBy(_ => random.Next()).ToList();
                break;
            default:
                question.Text = $"Which currency is used in {country.DisplayName}?";
                question.Answer = country.Currencies[0].Name;
                var ownCurrencies = country.Currencies.Select(c => c.Name).ToList();
                wrong = usable.Skip(1).Select(c => c.Currencies[0].Name)
                              .Where(x => !ownCurrencies.Contains(x)).ToList();
                break;
        }

        // Add the right answer to some wrong ones, then shuffle
        question.Choices = wrong.Distinct().Take(choiceCount - 1)
            .Append(question.Answer)
            .OrderBy(_ => random.Next())
            .ToList();

        return question;
    }
}
