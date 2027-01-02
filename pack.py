"""Build the release zip and write its entry into manifest.json.

Usage: python pack.py <github-owner> <version> [changelog]
"""
import datetime
import hashlib
import json
import pathlib
import shutil
import subprocess
import sys
import zipfile

ROOT = pathlib.Path(__file__).resolve().parent
OWNER = sys.argv[1]
VERSION = sys.argv[2]
CHANGELOG = sys.argv[3] if len(sys.argv) > 3 else ""
REPO = "jellyfin-plugin-letterboxd-link"
GUID = "86f1102a-2124-4141-9864-d83de2288a58"
TARGET_ABI = "10.11.0.0"
PROJECT = ROOT / "Jellyfin.Plugin.LetterboxdLink"

out = PROJECT / "bin" / "Release" / "net9.0"
shutil.rmtree(out, ignore_errors=True)
subprocess.run(["dotnet", "build", str(PROJECT / "Jellyfin.Plugin.LetterboxdLink.csproj"), "-c", "Release",
                f"-p:AssemblyVersion={VERSION}", f"-p:FileVersion={VERSION}"], check=True)

dist = ROOT / "dist"
dist.mkdir(exist_ok=True)
zip_path = dist / f"letterboxd-link_{VERSION}.zip"
with zipfile.ZipFile(zip_path, "w", zipfile.ZIP_DEFLATED) as z:
    z.write(out / "Jellyfin.Plugin.LetterboxdLink.dll", "Jellyfin.Plugin.LetterboxdLink.dll")
checksum = hashlib.md5(zip_path.read_bytes()).hexdigest()

manifest_path = ROOT / "manifest.json"
manifest = json.loads(manifest_path.read_text(encoding="utf-8-sig")) if manifest_path.exists() else []
if not manifest or manifest[0].get("guid") != GUID:
    manifest = [{
        "guid": GUID,
        "name": "Letterboxd Link",
        "description": "Adds a Letterboxd link to the external links of movie pages, from their TMDb or IMDb id. No API key needed.",
        "overview": "Letterboxd link on movie pages",
        "owner": OWNER,
        "category": "Metadata",
        "versions": [],
    }]
entry = {
    "version": VERSION,
    "changelog": CHANGELOG or f"See https://github.com/{OWNER}/{REPO}/releases/tag/v{VERSION}",
    "targetAbi": TARGET_ABI,
    "sourceUrl": f"https://github.com/{OWNER}/{REPO}/releases/download/v{VERSION}/{zip_path.name}",
    "checksum": checksum,
    "timestamp": datetime.datetime.now(datetime.timezone.utc).strftime("%Y-%m-%dT%H:%M:%SZ"),
}
manifest[0]["imageUrl"] = f"https://raw.githubusercontent.com/{OWNER}/{REPO}/main/images/icon.png"
manifest[0]["versions"] = [entry] + [v for v in manifest[0]["versions"] if v["version"] != VERSION]
manifest_path.write_text(json.dumps(manifest, indent=2) + "\n", encoding="utf-8")
print(zip_path, checksum)
