# Parcel pickup check (Windows .NET)

Here is a Windows .NET project in C# that handles this case. Releases a parcel only to the face that matches the order.

The collector scans their face at the counter and the match runs against the order photo.

I used the FaceOnLive SDK for the biometric part. Its docs cover the engine settings.

## Setup

1. Start the recognition service on port 8092.
2. Point `Reference:ImagePath` at a reference photo in `appsettings.json`, or set `Reference__ImagePath`.
3. Run `dotnet run` and open the URL it prints.

## Files

- `Check.csproj`
- `Program.cs`
- `frontend/index.html`
- `frontend/styles.css`
- `frontend/app.js`

## Gotchas

Keep the engine files next to the built executable, or the service can't find them.

I tested this on a couple of devices only. Your results may differ.
