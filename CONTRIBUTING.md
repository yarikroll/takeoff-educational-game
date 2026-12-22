# Contributing

Thanks for helping improve takeoff-educational-game. Changes to lessons, documentation and the flight model are welcome. Keep pull requests focused and do not include SimplePlanes game files, assemblies or other assets.

## Set up

1. Install the .NET 8 SDK to run the test suite.
2. Clone this repository and open a terminal in its root directory.
3. Run the tests:

   ```sh
   dotnet test tests/Takeoff.Tests.csproj --configuration Release
   ```

The tests cover the flight model and lesson calculations and do not require SimplePlanes. Building the Unity plugin requires a local SimplePlanes installation and its managed assemblies. From Windows, build with:

```powershell
dotnet build src -c Release -p:GameDir="C:\Games\SimplePlanes"
```

Replace the example path with your installation directory. The plugin targets the Windows GOG Mono build; other game versions may not expose the same APIs.

## Submit a change

- Open an issue first for a large feature or a change to the model's assumptions.
- Keep game logic and visuals unchanged unless the change is specifically about them.
- Add or update focused tests for changed model behavior.
- Describe the motivation, the change and how you tested it in your pull request.
- Do not commit generated build output, game files or credentials.

## Images and sounds

Do not upload game files or third-party assets without permission. For README captures, replace the placeholders using the guidance in [`docs/images/README.md`](docs/images/README.md) and make sure you have permission to share the media.
