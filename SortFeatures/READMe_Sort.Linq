<Query Kind="Program" />

void Main()
{
    string readme = @"
# LINQ Sorting Syntax Overview

## 🔹 Purpose

This module demonstrates how to perform sorting in LINQ using both **method syntax** and **query syntax**. It includes examples of **single-level** and **multi-level** sorting, with labeled output using `.Dump()` for LINQPad clarity.

## 🔹 Included Snippets

| Filename                                      | Description                                      | Syntax Style     |
|----------------------------------------------|--------------------------------------------------|------------------|
| `SortNames_QuerySyntax.linq`                 | Sorts a list of names alphabetically             | Query Syntax     |
| `SortNames_MethodSyntax.linq`                | Sorts a list of names alphabetically             | Method Syntax    |
| `SortAuthors_MultiLevel_MethodSyntax.linq`   | Sorts authors by last name, then first name      | Method Syntax    |
| `SortAuthors_MultiLevel_QuerySyntax.linq`    | Same as above, using query syntax                | Query Syntax     |

## 🔹 Key Concepts

- Method syntax uses chained extension methods like `.OrderBy()` and `.ThenBy()`.
- Query syntax uses `from`, `orderby`, and `select` keywords.
- Multi-level sorting is achieved with `.ThenBy()` or comma-separated `orderby` clauses.
- `.Dump()` provides rich output in LINQPad; `Console.WriteLine()` is a fallback.

## 🔹 Syntax Comparison

### Method Syntax

    var sorted = authors
        .OrderBy(a => a.Last)
        .ThenBy(a => a.First)
        .ToList();

### Query Syntax

    var sorted =
        from a in authors
        orderby a.Last, a.First
        select a;

## 🔹 Common Gotchas

- LINQPad requires all logic inside `void Main()` in C# Statements mode.
- `.Dump()` only works when the Results pane is active.
- Query syntax doesn’t support `.ThenBy()`—use comma-separated `orderby` instead.

## 🔹 Suggested Next Modules

- `README_Joins.md` — for inner joins, group joins, and left outer joins
- `README_Debugging.md` — for `.Dump()`, `Util.Highlight()`, and conditional probes
- `README_Collections.md` — for sorting arrays, lists, and custom objects
";

    readme.Dump("README_Sorting.md Preview");
}
