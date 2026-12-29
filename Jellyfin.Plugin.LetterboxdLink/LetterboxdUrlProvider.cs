using System.Collections.Generic;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Entities.Movies;
using MediaBrowser.Controller.Providers;
using MediaBrowser.Model.Entities;

namespace Jellyfin.Plugin.LetterboxdLink;

/// <summary>
/// Gives movies a "Letterboxd" external link. Letterboxd sends https://letterboxd.com/tmdb/{id}
/// and https://letterboxd.com/imdb/{id} to the page of that film, so the ids Jellyfin already
/// has are enough. TMDb comes first: Letterboxd's catalog is built on it.
/// </summary>
public class LetterboxdUrlProvider : IExternalUrlProvider
{
    /// <inheritdoc />
    public string Name => "Letterboxd";

    /// <inheritdoc />
    public IEnumerable<string> GetExternalUrls(BaseItem item)
    {
        if (item is not Movie)
        {
            yield break;
        }

        if (item.TryGetProviderId(MetadataProvider.Tmdb, out var tmdbId) && int.TryParse(tmdbId, out var tmdb) && tmdb > 0)
        {
            yield return "https://letterboxd.com/tmdb/" + tmdb + "/";
        }
        else if (item.TryGetProviderId(MetadataProvider.Imdb, out var imdbId)
            && imdbId.StartsWith("tt", System.StringComparison.OrdinalIgnoreCase))
        {
            yield return "https://letterboxd.com/imdb/" + System.Uri.EscapeDataString(imdbId.Trim()) + "/";
        }
    }
}
