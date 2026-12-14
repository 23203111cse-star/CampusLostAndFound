# Repair notes — Campus Lost and Found

This update keeps the existing ASP.NET Core MVC layout and layered project structure. The main repairs are:

1. **Claim privacy:** claim details are now restricted to the requester and Admin/Staff.
2. **Public delivery page:** the public page shows only the item title and return date; claimant/finder names, contact information, proof references and internal notes remain on the staff-only admin page.
3. **Claim workflow:** claim creation rejects self-claims, closed/non-open items and duplicate active claims. Review/reject/handover transitions are checked before updating data.
4. **Database integrity:** handover and rejection changes now use EF Core transactions rather than disabling SQLite foreign-key checks.
5. **Item image upload:** uploads are limited to five JPG/PNG/WEBP images, 5 MB each, and the file signature is checked. Files receive generated names.
6. **Item editing:** leaving the image input empty keeps existing images. Supplying new images replaces the old set; old files are deleted only after the database update succeeds.
7. **Runtime configuration:** Development exception details are limited to Development. Production uses the error handler, HSTS and HTTPS redirection. Runtime uploads are served by static-file middleware.
8. **Solution and tests:** the test project is included in the solution, and the handover tests now expect the application's documented "Approve & Mark as Delivered" behavior.
9. **Git hygiene:** generated build output, local databases and user uploads are excluded by `.gitignore`.

## Important verification note

The editing environment used to prepare this ZIP did not have the .NET SDK installed, so a fresh `dotnet build` / `dotnet test` could not be run here. After extracting the ZIP on a machine with the .NET 9 SDK, run the commands in `CampusLostAndFound/README.md` and resolve any machine-specific package restore or runtime issues before deployment.

The included SQLite database and existing item photos are retained for continuity. Do not commit the database or uploaded user files to a public Git repository.
