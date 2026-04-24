# 360 Room

Local 360-degree panorama viewer built with a single WebGL HTML file and an optional Windows WebView2 wrapper app.

## Run The HTML Viewer

Open `360-space.html` directly in a browser.

Controls:

- Drag to look around.
- Mouse wheel to zoom.
- `A`: toggle auto-rotate.
- `R`: reset view.
- `+`: load a local panorama image.
- `S`: save the procedural panorama texture.

The UI hides automatically so the panorama stays immersive.

## Build The Windows App

Requirements:

- Windows 10/11
- .NET SDK 10 or newer
- Microsoft Edge WebView2 Runtime

Build:

```powershell
dotnet publish .\Room360App\Room360App.csproj -c Release -r win-x64 --self-contained false -p:PublishSingleFile=false
```

Run:

```powershell
.\Room360App\bin\Release\net10.0-windows\win-x64\publish\Room360.exe
```

To distribute the current build style, share the whole `publish` folder, not only the `.exe`.

## Generate A Real 360 Image

`360-space-prompt.txt` contains a ready-to-use prompt for generating a 2:1 equirectangular panorama with `gpt-image-2`.

Recommended target:

- Model: `gpt-image-2`
- Size: `3840x1920`
- Quality: `high`
- Format: `jpeg`

After generating the panorama, use the `+` button in the viewer to load it locally.

