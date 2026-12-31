# ExpressiveFit
A C# library with expressive models to interact with the content of .FIT-files.

### Installation
The package is published to GitHub Packages, which requires a GitHub account even for public packages.

1. Create a [personal access token (classic)](https://github.com/settings/tokens) with the `read:packages` scope.
2. Add the package source. The token is stored in clear text in your user-level NuGet config, so do not commit it to a repository.
   ```bash
   dotnet nuget add source https://nuget.pkg.github.com/VemundFredriksen/index.json --name ExpressiveFit --username YOUR_GITHUB_USERNAME --password YOUR_TOKEN --store-password-in-clear-text
   ```
3. Install the package. Keep nuget.org as a source as well, since dependencies are fetched from there.
   ```bash
   dotnet add package ExpressiveFit
   ```

The package supports .NET 8 and .NET 10. The `.nupkg` files are also attached to each [release](https://github.com/VemundFredriksen/ExpressiveFit/releases).

### Usage

Read a .FIT-file
```cs
// From file path
Activity activity = ReadUtils.ReadFile("my_fit_file.fit");

// From file stream
FileStream stream = File.OpenRead("my_fit_file.fit");
Activity activity = ReadUtils.ReadFile(stream);

// From directory
List<Activity> activities = await ReadUtils.ReadDirectory("mydir/");
```

Interact with expressive activity models
```cs
var activity = ReadUtils.ReadFile("my_fit_file.fit");

var averageSpeedKilometersPerHour = activity.PaceCharacteristics.Average.KilometersPerHour;
var maxHeartRate = activity.HeartRateCharacteristics.Max;
var averageHeartRateLap2 = activity.Laps[1].HeartRateCharacteristics.Average;
var heartRateSeries = activity.HeartRateCharacteristics.Series;
```

Heart rate, cadence, power and pace characteristics are `null` when the file does not contain the data. Cadence is given in steps per minute for sports on foot, otherwise in revolutions or strokes per minute.

Get duration and average speed with or without pauses
```cs
var elapsedTime = activity.TimeCharacteristics.Duration;
var activeTime = activity.TimeCharacteristics.ActiveDuration;
var averageSpeed = activity.PaceCharacteristics?.Average.KilometersPerHour;
var activeAverageSpeed = activity.PaceCharacteristics?.ActiveAverage.KilometersPerHour;

// When the timer was stopped
foreach (var pause in activity.Pauses)
    Console.WriteLine($"{pause.Start} - {pause.End} ({pause.Duration})");
```

Simply check the model definitions in `/src/ExpressiveFit/Models/Activity/` to see all available data fields.

### Releasing
Run the **Release** workflow from `main` under Actions and choose `patch`, `minor` or `major`. It calculates the next version from the latest `v*` tag, runs the tests, publishes the package and creates a GitHub release.

### License
ExpressiveFit is licensed under the [MIT License](https://github.com/VemundFredriksen/ExpressiveFit/blob/main/LICENSE). Dependencies, including the FIT SDK, are subject to their own license terms.

This project is not affiliated with or endorsed by Garmin. Garmin and FIT are trademarks of their respective owners.
