namespace MouseTranslation.Services;

public interface ITranslator
{
    Task<string> TranslateAsync(string text, CancellationToken cancellationToken);
}
