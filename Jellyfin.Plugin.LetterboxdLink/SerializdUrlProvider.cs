using System.Collections.Generic;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Entities.TV;
using MediaBrowser.Controller.Providers;
using MediaBrowser.Model.Entities;

namespace Jellyfin.Plugin.LetterboxdLink;

/// <summary>
/// Gives series a "Serializd" external link. Serializd addresses shows by their TMDb id:
/// https://www.serializd.com/show/{id}.
/// </summary>
public class SerializdUrlProvider : IExternalUrlProvider
{
    /// <inheritdoc />
    public string Name => "Serializd";

    /// <inheritdoc />
    public IEnumerable<string> GetExternalUrls(BaseItem item)
    {
        if (item is Series
            && item.TryGetProviderId(MetadataProvider.Tmdb, out var tmdbId)
            && int.TryParse(tmdbId, out var tmdb)
            && tmdb > 0)
        {
            yield return "https://www.serializd.com/show/" + tmdb;
        }
    }
}
