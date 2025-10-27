<Query Kind="Program" />

/*
# LINQ Module: SelectMany vs Nested Loops

## 🧠 Overview
This module explores how to flatten nested collections in LINQ using two approaches:
- `SelectMany` — a concise LINQ method for flattening child collections
- Manual nested loops — a procedural alternative for learners new to LINQ

Both queries operate on the same sample data and produce identical output: a flat list of child objects with their associated `ParentId`.

---

## 📂 Included Queries

| File Name                        | Description                                                  |
|----------------------------------|--------------------------------------------------------------|
| `SelectMany_FlattenChildren.linq` | Uses `SelectMany` to flatten all child collections into a single list |
| `SelectMany_UseNestedLoops.linq` | Uses manual nested loops to achieve the same result without LINQ |

---

## 🔍 Learning Objectives

- Understand how `SelectMany` flattens nested collections
- Compare LINQ syntax with traditional loop-based logic
- Recognize when to use each approach based on readability, performance, and context

---

## 🧪 Sample Output

```plaintext
{ Name = "Sam", ParentId = 1 }
{ Name = "Taylor", ParentId = 1 }
{ Name = "Casey", ParentId = 2 }
