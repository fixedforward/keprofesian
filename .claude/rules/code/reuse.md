# Reuse before duplicating

Before writing new code, look for something that already exists and reuse or extend it
(e.g. add a parameter or flag) instead of copy-pasting an existing implementation into a
near-identical new one. This applies to test helpers too: prefer
`TestData.MasterMember(isActive: false)` over a separate `TestData.InactiveMasterMember()`.

## In plans and implementations

When you make a plan or start an implementation, include a section called
"Existing code to reuse/extend":
- List the existing classes, methods, helpers or patterns you found that the change can
  build on (add a parameter, overload, flag, or new case) instead of writing new code.
- Say for each one if you plan to reuse it, extend it, or not use it, and why.
- If nothing fits, say so and list where you looked.
- If you're not sure whether to extend existing code or write new code, don't decide
  alone — ask me. In a plan, put it as an open question. Otherwise, ask in chat before you
  write the code.
