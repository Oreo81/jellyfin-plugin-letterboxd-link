using System;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Model.Plugins;
using MediaBrowser.Model.Serialization;

namespace Jellyfin.Plugin.LetterboxdLink;

/// <summary>
/// Adds a Letterboxd link to the external links of every movie. No API key: Letterboxd
/// redirects its /tmdb/ and /imdb/ addresses to the film page.
/// </summary>
public class Plugin : BasePlugin<BasePluginConfiguration>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Plugin"/> class.
    /// </summary>
    /// <param name="applicationPaths">The application paths.</param>
    /// <param name="xmlSerializer">The XML serializer.</param>
    public Plugin(IApplicationPaths applicationPaths, IXmlSerializer xmlSerializer)
        : base(applicationPaths, xmlSerializer)
    {
    }

    /// <inheritdoc />
    public override string Name => "Letterboxd Link";

    /// <inheritdoc />
    public override Guid Id => Guid.Parse("86f1102a-2124-4141-9864-d83de2288a58");

    /// <inheritdoc />
    public override string Description
        => "Adds a Letterboxd link to movie pages and a Serializd link to series pages, from their TMDb (or IMDb) id. No API key needed.";
}
