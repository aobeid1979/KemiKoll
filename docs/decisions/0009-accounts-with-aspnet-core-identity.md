# 9. User accounts with ASP.NET Core Identity, data separated per company

- **Status:** Accepted
- **Date:** 2026-12-10

## Context

Until now SDBkoll was a one-person tool on one computer: no sign-in, and every product
belongs to "the" inventory. Before any other workshop can use it, three things are needed:

- people sign in;
- a company has one or more users (the owner invites colleagues);
- a company sees **only its own** products, data sheets, files and exports.

Options for sign-in:

1. **ASP.NET Core Identity**, Microsoft's built-in account system for .NET: email and password,
   stored in our own database. No outside service, no cost.
2. An outside identity service (Microsoft Entra ID, Auth0, …): less code for us, but an
   account and often a monthly cost per user, and one more service to depend on.
3. Only "Sign in with Microsoft/Google": simple for users who have those accounts, but not
   every small workshop does.

## Decision

- Sign-in uses **ASP.NET Core Identity** with **email and password**, a cookie in the browser,
  and the user tables in the **same PostgreSQL database**. "Sign in with Microsoft/Google" can be
  added to Identity later without changing the rest.
- **Every page requires sign-in**, except the sign-in and registration pages.
- Data is separated per **company** (*tenant*): every product row carries the id of its company,
  and every query is filtered by the signed-in user's company. Tests prove that one company
  cannot see another's data.
- **The database is required.** The in-memory storage (used when no connection string was
  configured) cannot keep accounts, so the app now stops with a clear message without a database.
  The in-memory classes stay only for tests until they are no longer needed.

The work is done in small pull requests: require the database → Identity tables → sign-in and
registration pages → company per user → filter all data by company → invite a colleague →
company settings.

## Consequences

- Running the app needs PostgreSQL (Docker Desktop locally), which has been the normal setup since v0.4.0.
- Password storage, lockout after failed attempts and secure cookies come from Identity, which
  is maintained by Microsoft; we do not write our own password code.
- Sending email (confirm address, reset password, invitations) needs an email service later;
  until then, those steps are shown on screen during development.
