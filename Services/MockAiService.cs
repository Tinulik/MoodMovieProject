namespace MovieMood.Services;

public class AiAdvice
{
    public string Message { get; set; } = string.Empty;
    public string SuggestedGenre { get; set; } = string.Empty;
}

public interface IMockAiService
{
    AiAdvice GetAdvice(string mood, string genre);
}

public class MockAiService : IMockAiService
{
    public AiAdvice GetAdvice(string mood, string genre)
    {
        var (text, suggested) = mood switch
        {
            "Весел" => ("Страхотно настроение! Нещо забавно ще го запази такова.", "Комедия"),
            "Тъжен" => ("Понякога най-доброто е нещо топло и ободряващо.", "Комедия"),
            "Уморен" => ("Подходящо е нещо лесно за гледане, без сложен сюжет.", "Комедия"),
            "Развълнуван" => ("Енергията ти ще пасне на динамичен филм.", "Екшън"),
            "Романтичен" => ("Подходящо време за нещо сърдечно.", "Романтика"),
            _ => ("Ще потърся нещо подходящо.", genre)
        };

        var message = suggested == genre
            ? $"{text} {genre} е чудесен избор."
            : $"{text} Избра {genre}, но ти препоръчвам да обмислиш и {suggested}.";

        return new AiAdvice { Message = message, SuggestedGenre = suggested };
    }
}