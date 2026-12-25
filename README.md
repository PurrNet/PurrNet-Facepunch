# Facepunch for PurrNet Lion

Runs [PurrNet Lion](https://github.com/PurrNet/PurrNet)'s `SteamTransport` on [Facepunch.Steamworks](https://github.com/Facepunch/Facepunch.Steamworks) instead of Steamworks.NET. Includes Facepunch.Steamworks 2.5.2 and the Steam native libraries.

## Install

In a project with no Steam library yet, select a `SteamTransport` and press **Add Facepunch.Steamworks to Package Manager**. Or add it by git URL in the Package Manager:

```
https://github.com/PurrNet/PurrNet-Facepunch.git?path=/Assets/PurrNetFacepunch#release
```

- Needs [PurrNet Lion](https://github.com/PurrNet/PurrNet)
- Don't install it next to Steamworks.NET. Both use the `Steamworks` namespace.
- Delete any copy of Facepunch.Steamworks in your `Assets` folder first
- For the development version, use `#dev` instead of `#release`

## Use

Start Steam yourself, for example with `Steamworks.SteamClient.Init(appId)`, then use `SteamTransport` as usual.

Differences from Steamworks.NET:

- Send rate and send buffer size apply to every Steam connection in the process
- The dedicated server toggle does nothing. Facepunch.Steamworks picks the interface itself.
- A connection closed by a failed send always reports `Timeout`

## License

[MIT](./LICENSE). Facepunch.Steamworks is MIT licensed by Facepunch Studios. Its license is in `Assets/PurrNetFacepunch/Plugins`.
