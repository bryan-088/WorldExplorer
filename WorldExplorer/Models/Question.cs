namespace WorldExplorer.Models;

public class Question
{
    public string Text { get; set; } = "";
    public string? FlagUrl { get; set; }
    public List<string> Choices { get; set; } = new();
    public string Answer { get; set; } = "";
}

