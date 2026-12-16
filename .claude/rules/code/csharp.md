---
paths:
  - "**/*.cs"
---

# C# rules

## Collection checks

Prefer comparing `Count` to 0 rather than using `Any()` when checking whether a
collection is empty/non-empty — it's clearer and faster.

## Namespaces

When you create or move a file, check that its namespace is correct before you finish:
- The namespace must match the project's root namespace plus the folder path
  (e.g. `src/ProfesiJemaat.Services/MasterList/MasterListParser.cs` → `ProfesiJemaat.Services.MasterList`).
- Match the namespace style used by sibling files in the same folder (file-scoped vs block).
- Check `using` statements in callers and tests still resolve after the change.
- Check test files mirror the namespace of the code they test (e.g. `ProfesiJemaat.Services.Tests.MasterList`).

## Unused usings

Before you finish any code change, remove `using` statements that are no longer used:
- In every file you created or edited.
- In files your change affected indirectly, e.g. callers and tests of a type you removed,
  renamed or moved, where the old `using` now points at nothing needed.
- Don't guess: a `using` can be needed for something easy to miss (e.g. `System` for
  `Environment` or `Math`, or `System.Linq` for extension methods). Check the file really
  uses nothing from it, and build afterwards to confirm.

## Method naming

If a method uses async functionality inside it, its name must end with `Async`.
