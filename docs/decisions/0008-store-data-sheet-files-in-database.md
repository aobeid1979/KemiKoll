# 8. Store the data sheet PDF files in the database

- **Status:** Accepted
- **Date:** 2026-11-29

## Context

Until now KemiKoll read an uploaded safety data sheet, kept the facts (revision date,
language, file name) and threw the file away. A workshop must be able to show the
actual data sheet, for example to an employee or at an inspection, so the original
PDF has to be kept and opened later.

The files are small (usually 100 KB – 2 MB, at most 20 MB, the upload limit) and few:
a small workshop has tens or hundreds of products. There are two common places to keep them:

1. **In PostgreSQL**, as binary data (`bytea`).
2. **On disk** (or later in cloud storage), with only the path in the database.

## Decision

The files are stored **in PostgreSQL**, in their own table `safety_data_sheet_files`:
one row per data sheet (`sheet_id` is both the key and the link), with the bytes, the
size and when it was stored.

- **One place to back up.** A database backup contains the data sheets *and* their files.
  A folder next to the database is easy to forget, and the two can get out of step.
- **Deleting stays correct.** The table is linked to `safety_data_sheets` with
  `ON DELETE CASCADE`, so removing a data sheet or a product removes its file too.
- **No extra setup.** No folder to create, no Docker volume, no file permissions.
- **Separate table.** Listing data sheets (for the status in the product list) never
  loads file contents; only "Open PDF" does.

The Application layer only knows `IDataSheetFileStore`, so the storage can change later
without touching the use cases or screens.

## Consequences

- The database grows with the files: 200 data sheets × 1 MB ≈ 200 MB, which PostgreSQL
  handles without problems.
- If KemiKoll later serves many companies with many large files, cloud storage
  (for example Azure Blob Storage) can implement the same `IDataSheetFileStore`, with a
  migration that moves the existing files.
- Data sheets added before this change have no file. They keep working, just without
  "Open PDF"; the user can add the PDF again as a new version.
