namespace WorldExplorer.Models;

public class QuizResult
{
    public DateTime Date { get; set; }
    public int Score { get; set; }
    public int Total { get; set; }
    public double Percent => Total == 0 ? 0 : 100.0 * Score / Total;
}
