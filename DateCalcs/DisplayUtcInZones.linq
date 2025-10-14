<Query Kind="Statements" />

// DisplayUtcInZones.linq
var utcNow = DateTime.UtcNow;
"UTC Time:".Dump(); utcNow.ToString("F").Dump();

var zones = new[] {
    "Eastern Standard Time",
    "Pacific Standard Time",
    "Tokyo Standard Time",
    "GMT Standard Time",
    "India Standard Time"
};

foreach (var zoneId in zones)
{
    try
    {
        var tz = TimeZoneInfo.FindSystemTimeZoneById(zoneId);
        var converted = TimeZoneInfo.ConvertTimeFromUtc(utcNow, tz);
        $"{zoneId}:".Dump(); converted.ToString("F").Dump();
    }
    catch (TimeZoneNotFoundException)
    {
        $"Zone not found: {zoneId}".Dump();
    }
}
