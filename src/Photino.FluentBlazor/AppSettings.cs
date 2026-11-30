using System.Text.Json;

namespace Photino.FluentBlazor;

public class AppSettings
{
    public const string APPLICATION_NAME = "Photino.FluentBlazor";
    public const string JSON_FILE_NAME = "appsettings.json";

    public string? DefaultLanguage { get; set; }
    private string _appDataPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), APPLICATION_NAME);
    public string AppDataPath
    {
        get => _appDataPath;
        set => _appDataPath = value;
    }
    public async Task SaveAsync(CancellationToken cancellationToken = default)
    {
        string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, JSON_FILE_NAME);

        if (File.Exists(filePath))
        {
            var options = new JsonSerializerOptions { WriteIndented = true };

            await using FileStream createStream = File.Create(filePath);
            await JsonSerializer.SerializeAsync(createStream, this, options, cancellationToken);
        }
    }
}
