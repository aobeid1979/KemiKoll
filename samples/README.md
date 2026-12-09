# Data sheet samples

SDBkoll reads safety data sheets with fixed rules ([decision 0006](../docs/decisions/0006-rule-based-extraction-first.md)).
Samples make sure a change to the rules does not break what already works.

## Public samples (in the repository)

`tests/SDBkoll.Application.Tests/Documents/Samples/`: data sheet **texts written for this project**,
modelled on real layouts that needed a rule. Each sample is `name.txt` plus `name.expected.json`.
They run in CI.

## Your own PDFs (private, never uploaded)

Real data sheets belong to their manufacturers, so they are not published here. Test them on your
own computer instead:

1. Put the PDFs in **`samples/private/`** (create the folder). Git ignores it.
2. Run the tests: `dotnet test`
3. For each new PDF the test writes `name.actual.json` next to it and fails once.
   Open it and check every value against the PDF.
4. If it is right, rename it to `name.expected.json`. If something is wrong, that is a case for
   a new rule: tell us what the PDF says and what SDBkoll found.
5. From then on, `dotnet test` warns if a later change gives a different result for that PDF.
