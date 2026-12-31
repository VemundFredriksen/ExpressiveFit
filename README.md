# ExpressiveFit
A C# library with expressive models to interact with the content of .FIT-files.

### Installation
Simply clone this repository and reference the project `ExpressiveFit.csproj`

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
var elapsedTime = activity.TimeCharacterstics.Duration;
var activeTime = activity.TimeCharacterstics.ActiveDuration;
var averageSpeed = activity.PaceCharacteristics?.Average.KilometersPerHour;
var activeAverageSpeed = activity.PaceCharacteristics?.ActiveAverage.KilometersPerHour;

// When the timer was stopped
foreach (var pause in activity.Pauses)
    Console.WriteLine($"{pause.Start} - {pause.End} ({pause.Duration})");
```

Simply check the model definitions in `/src/ExpressiveFit/Models/Activity/` to see all available data fields.
