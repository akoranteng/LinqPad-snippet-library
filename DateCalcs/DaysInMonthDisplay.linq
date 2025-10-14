<Query Kind="Statements" />

// DaysInMonthDisplay.linq
int year = DateTime.Today.Year;
int month = 10; // October

int daysInMonth = DateTime.DaysInMonth(year, month);
$"Days in {year}-{month:D2}:".Dump();

Enumerable.Range(1, daysInMonth)
    .Select(day => new DateTime(year, month, day))
    .Dump();
