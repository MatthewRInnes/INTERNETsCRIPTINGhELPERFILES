## Errors I encountered and how they were fixed

This file lists the build errors I saw, the lines of code that caused them, and the fixes I made, in the order they appeared.

---

### 1. `'Cds' does not contain a definition for 'Count'`

**Error message**

- `C:\Users\matth\OneDrive\Desktop\Cds\Program.cs(27,9): error CS0117: 'Cds' does not contain a definition for 'Count'`

**Problem line (before)**

```csharp
// This checks if the list called "films" above has anything in it.
// The name "films" here is the same list created on the line: List<Film> films = db.Films.ToList();
if (Cds.Count == 0)
```

Here, `Cds` is the **type** (the class), not the **list**. The `Count` value lives on the list of CDs we created, not on the class itself.

**Fixed lines (after)**

```csharp
// This gets all rows from the CDs table using the Cds DbSet in CdsContext.cs.
// The word "Cds" here must match the class name in CdsEntities.cs, and "Cds" must match the DbSet name in CdsContext.cs.
List<Cds> cdsList = db.Cds.ToList();

// This checks if the list called "cdsList" above has anything in it.
// The name "cdsList" here is the same list created on the line: List<Cds> cdsList = db.Cds.ToList();
if (cdsList.Count == 0)
```

**Plain English explanation**

- I created a **list variable** called `cdsList` to hold all the CDs.
- I then used `cdsList.Count` to ask “how many CDs are in this list?”.
- The key idea: `Count` belongs to the **list**, not to the **Cds class** itself.

---

### 2. `'Cds' is a type, which is not valid in the given context`

**Error message**

- `C:\Users\matth\OneDrive\Desktop\Cds\Program.cs(39,25): error CS0119: 'Cds' is a type, which is not valid in the given context`

**Problem line (before)**

```csharp
foreach (Cds Cds in Cds)
```

Here, `Cds` was being used **twice**:

- once as the **type** (`Cds` with capital C), and
- again as the **collection to loop over**, which was wrong.

**Fixed lines (after)**

```csharp
// This goes through each item in the "cdsList" list.
// The word "cdsList" here is again the same list made earlier: List<Cds> cdsList = db.Cds.ToList();
// "Cds" with a capital C is the type (the shape of one CD record, defined in CdsEntities.cs).
// "cd" with a small c is a local variable name we chose for one CD while we loop.
// You can think of it as: for each CD (cd) in the list of CDs (cdsList).
foreach (Cds cd in cdsList)
```

**Plain English explanation**

- The first `Cds` (capital C) says “each item is of type Cds”.
- The second part, `in cdsList`, is the **actual list** we are looping over.
- I changed the variable name inside the loop to `cd` (small c) so it is clear we mean “one CD at a time” from the `cdsList`.

---

### 3. `'Cds' does not contain a definition for 'CdsID'`

**Error message**

- `C:\Users\matth\OneDrive\Desktop\Cds\Program.cs(54,34): error CS1061: 'Cds' does not contain a definition for 'CdsID' and no accessible extension method 'CdsID' accepting a first argument of type 'Cds' could be found`

**Related class (`CdsEntities.cs`)**

```csharp
public class Cds
{
    // This should match the ID column in the CDs table (for example CDID) so the right number is read and saved.
    public int CDID { get; set; }

    // This should match the Title column in the CDs table (the name of the CD).
    public string Title { get; set; } = string.Empty;

    // This should match the Year column in the CDs table (the year the CD came out).
    public string Artist { get; set; } = string.Empty;
    public int Year { get; set; }
    public string Genre { get; set; } = string.Empty;
}
```

Notice the property is called `CDID` (capital D), **not** `CdsID`.

**Problem line (before)**

```csharp
Console.WriteLine($"{Cds.CdsID}: {Cds.Title} ({Cds.Year})");
```

**Fixed lines (after)**

```csharp
// Here we are printing 3 values: the CDID, the Title and the Year.
// CDID, Title and Year must match the property names in the Cds class,
// and those property names should match the column names in the CDs table (CDID, Title, Year) in Cds.sql.
Console.WriteLine($"{cd.CDID}: {cd.Title} ({cd.Year})");
```

**Plain English explanation**

- The class uses the name `CDID`, so the code that prints the ID must also use `CDID`.
- I also changed `Cds.` to `cd.` so it matches the loop variable (`foreach (Cds cd in cdsList)`).
- This keeps the names in three places lined up:
  - the table: `CDID`, `Title`, `Year`
  - the class: `CDID`, `Title`, `Year`
  - the print line: `cd.CDID`, `cd.Title`, `cd.Year`

---

### Summary

In short, these fixes were all about:

- **Using the list variable** (`cdsList`) when asking for `Count`.
- **Using a clear loop variable** (`cd`) when looping through the list.
- **Making sure property names** in the code (`CDID`, `Title`, `Year`) match the ones in the `Cds` class and the `CDs` table.

