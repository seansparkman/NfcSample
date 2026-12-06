# NFC Sample

A .NET MAUI app for Android and iOS that writes a profile to an NFC tag and shows it when the tag is read. It started as a Windows Phone 8.1 sample for the talk "The Magic of NFC" and now uses [Plugin.NFC](https://github.com/franckbour/Plugin.NFC).

## How it works

- **Write tag:** choose a profile, tap **Write tag**, and hold the phone near a tag. The app writes one NDEF MIME record of type `application/vnd.seansparkman.nfcsample` with the payload `ProfileId=3`.
- **Read tag:** tap **Read tag** and hold the phone near a tag written by the app. Its profile appears at the top.
- **Android only:** tapping a written tag while the app isn't reading opens the app on that profile, through an intent filter for the MIME type.

## Building

You need the .NET 10 SDK with the `maui-android` and `maui-ios` workloads. `global.json` pins SDK 10.0.103, because that's the feature band the workloads are installed for on this machine. Change it if yours are installed for a different band.

```bash
dotnet build NfcSample/NfcSample.csproj -f net10.0-android
```

The iOS build needs the Xcode version that your .NET for iOS pack expects. If the default Xcode is older, point the build at the right one:

```bash
DEVELOPER_DIR=/Applications/Xcode-26.6.0.app/Contents/Developer dotnet build NfcSample/NfcSample.csproj -f net10.0-ios -p:RuntimeIdentifier=iossimulator-arm64
```

## Testing on a phone

Simulators and emulators have no NFC, so the app shows "This device doesn't have NFC." Use a real phone.

- **Android:** any phone with NFC turned on.
- **iPhone:** iPhone 7 or later for reading, iOS 13 or later for writing. Device builds use `Platforms/iOS/Entitlements.Device.plist`, so the app ID needs the NFC Tag Reading capability in your Apple Developer account, and you need a provisioning profile that includes it.
