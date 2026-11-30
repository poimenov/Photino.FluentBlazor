using System.Globalization;
using Photino.FluentBlazor.Components.Pages;

namespace Photino.FluentBlazor.Services.Interfaces;

public interface IAppStateService
{
    string InitialLanguage { get; }
    void NotifyCultureChanged(CultureInfo culture);
    event Action<CultureInfo>? CultureChanged;
}