# Internship Management

Windows desktop app for a school to manage student internships, from the company's offer to the final grade.

C# (Windows Forms, .NET 10) and SQL Server. School project at ISGA Fès, 2026-2027, made in a team of two.

## What it does

| Step | Screen | What you do there |
| --- | --- | --- |
| 1 | Companies | Add, edit, search and delete companies |
| 2 | Internship offers | Publish offers with a type, a length and a number of places |
| 3 | Students | Manage students, their field and their level |
| 4 | Supervisors | Manage supervisors and their speciality |
| 5 | Assignment | Give an offer and a supervisor to a student who has no internship |
| 6 | Tracking | Follow internships: planned, in progress or finished |
| 7 | Evaluations | Grade the defence and the report of finished internships |
| 8 | Student record | See everything about one student on one page |
| 9 | Statistics | Students by field, internships by status, places by company |

## Rules the app enforces

- A student can only have one current or planned internship at a time.
- An offer cannot take more students than it has places.
- Only a finished internship can be evaluated, and only once.
- Creating an internship and linking the student happen in one transaction, so it is never saved halfway.

Basic rules such as grades from 0 to 20, valid dates and unique emails are also checked by the database itself.

## Security

- Passwords are never stored. The database only keeps a salted hash (PBKDF2, SHA-256, 100,000 rounds).
- Login is blocked for 30 seconds after 3 wrong attempts.
- Values typed by the user go to SQL Server as parameters, to prevent SQL injection.

## Run it

You need Windows, the [.NET 10 SDK](https://dotnet.microsoft.com/download) and SQL Server with SSMS.

1. Open `database/gestion_stages.sql` in SSMS and run it. **It deletes any existing database named `gestion_stages`**, then creates it again with sample data.
2. Start the app:

   ```
   cd GestionStages
   dotnet run
   ```

3. Log in with the demo account: user `admin`, password `demo-internships`.

The app connects to `localhost` with your Windows account. To use another server, change the line in `GestionStages/Connexion.cs`.

All companies, people, emails and phone numbers in the sample data are invented.

## Project structure

```
GestionStages/   the app: one file per screen (frm...), plus the custom controls
database/        gestion_stages.sql creates the database, vider_donnees.sql empties it
```

The interface is in English. The code, its comments and the database are in French.
