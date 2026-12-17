#!/usr/bin/env bash
# Builds "ECWP Winch Data.app" for macOS from the repository's root:
#
#   packaging/macos/build-app.sh [osx-arm64|osx-x64] [OUTPUT_DIR]
#
# The default is osx-arm64 (Apple silicon) into ./dist. Needs the .NET 10 SDK. The app is
# self-contained (no .NET install needed to run it) and signed ad hoc, so it runs on the Mac
# that built it; to give it to others, sign it with a Developer ID and notarize it:
#
#   codesign --force --deep --options runtime --sign "Developer ID Application: ..." APP
#   xcrun notarytool submit ZIP --keychain-profile PROFILE --wait
#   xcrun stapler staple APP
set -euo pipefail

rid="${1:-osx-arm64}"
out="${2:-dist}"
root="$(cd "$(dirname "$0")/../.." && pwd)"
project="$root/ECWP_Winch_Data_Program.Desktop/ECWP_Winch_Data_Program.Desktop.csproj"
version="$(sed -n 's:.*<Version>\(.*\)</Version>.*:\1:p' "$project" | head -n 1)"
app="$out/ECWP Winch Data.app"

case "$rid" in
    osx-arm64|osx-x64) ;;
    *) echo "build-app.sh: $rid isn't a macOS runtime (osx-arm64 or osx-x64)" >&2; exit 1 ;;
esac

publish="$(mktemp -d)"
trap 'rm -rf "$publish"' EXIT
dotnet publish "$project" -c Release -r "$rid" --self-contained true \
    -p:UseAppHost=true -o "$publish"

rm -rf "$app"
mkdir -p "$app/Contents/MacOS" "$app/Contents/Resources"
cp -R "$publish/." "$app/Contents/MacOS/"
cp "$root/packaging/macos/ECWP.icns" "$app/Contents/Resources/"
sed "s/__VERSION__/$version/g" "$root/packaging/macos/Info.plist" > "$app/Contents/Info.plist"

codesign --force --deep --sign - "$app"
codesign --verify --deep --strict "$app"
echo "Built $app ($version, $rid)"
