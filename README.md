# Letterboxd Link for Jellyfin

<p align="center"><img src="images/icon.png" alt="" width="480"></p>

A Jellyfin **10.11** plugin that adds a **Letterboxd** link to the external links of every
movie page, next to IMDb and TheMovieDb.

No API key and no account: Letterboxd sends `https://letterboxd.com/tmdb/<id>/` and
`https://letterboxd.com/imdb/<id>/` to the page of that film, so the ids Jellyfin already has
are enough. The TMDb id is used first, the IMDb id when there is no TMDb id.

Series get a **Serializd** link instead (Letterboxd only lists films):
`https://www.serializd.com/show/<tmdb id>`.

## Install

1. Dashboard → **Plugins** → **Repositories** → **+**, and add:

   ```
   https://raw.githubusercontent.com/Oreo81/jellyfin-plugin-letterboxd-link/main/manifest.json
   ```

2. Catalog → **Letterboxd Link** → Install, then restart Jellyfin.

## Build

```
python pack.py <github-owner> <version> [changelog]
```

## License

GPL-3.0, see [LICENSE](LICENSE).
