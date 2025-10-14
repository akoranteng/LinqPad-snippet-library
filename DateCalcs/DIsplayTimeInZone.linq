<Query Kind="Statements" />

// DisplayTimeInZone.linq
var zones = new[] {
    "Eastern Standard Time",
    "Pacific Standard Time",
    "UTC",
    "Tokyo Standard Time",
    "GMT Standard Time"
};

foreach (var zoneId in zones)
{
    try
    {
        var tz = TimeZoneInfo.FindSystemTimeZoneById(zoneId);
        var localTime = TimeZoneInfo.ConvertTime(DateTime.Now, tz);
        $"{zoneId}:".Dump(); localTime.ToString("f").Dump();
    }
    catch (TimeZoneNotFoundException)
    {
        $"Zone not found: {zoneId}".Dump();
    }
}
