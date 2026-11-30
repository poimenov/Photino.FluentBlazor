using System.Globalization;
using Microsoft.Extensions.Options;
using Photino.FluentBlazor.Services.Interfaces;

namespace Photino.FluentBlazor.Services;

public class AppStateService : IAppStateService
{
    private readonly string _initialLanguage;

    public AppStateService(IOptions<AppSettings> options)
    {
        _initialLanguage = options.Value.DefaultLanguage ?? string.Empty;
    }

    public string InitialLanguage => _initialLanguage;
    public void NotifyCultureChanged(CultureInfo culture) => CultureChanged?.Invoke(culture);
    public event Action<CultureInfo>? CultureChanged;
}
