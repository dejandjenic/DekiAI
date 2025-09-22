namespace DekiAI.Models;

public class OllamaConfiguration
{
    public string BaseUrl { get; set; } = "http://192.168.2.123:11434";
    public string ModelName { get; set; } = "mistral-nemo:12b";
    public int TimeoutSeconds { get; set; } = 30;
}
