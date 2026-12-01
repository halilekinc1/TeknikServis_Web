# TeknikServis_Web

## Project Overview

An ASP.NET Web Forms web site for a technical service and product tracking business. It displays company information and products from a SQL Server database, accepts contact messages, and lets a visitor look up a product's service status by serial number. The page text is in Turkish.

The desktop management application for the same database is the separate [Teknik-Servis](https://github.com/halilekinc1/Teknik-Servis) repository.

## Features

- Home page (`Default.aspx`) with:
  - "About" content and product list read from the database (`TblHakkımızda`, `TblUrun`)
  - A contact form that saves the message into `Tblİletisim`
- Product tracking page (`WebForm1.aspx`) that queries `Tbluruntakıp` by serial number
- Shared master pages (`Site1.Master`, `NestedMasterPage1.master`)

## Technologies Used

- C#, ASP.NET Web Forms, .NET Framework 4.6.1
- Entity Framework 6.2.0 (database-first model `Entity/Model1.edmx`)
- SQL Server
- Front-end template by W3Layouts (Creative Commons Attribution 3.0, see `TeknikServis_Web1/Entity/web/w3layouts-License.txt`)

## Project Structure

```
TeknikServis_Web1.sln
TeknikServis_Web1/
├── Default.aspx            Home page
├── WebForm1.aspx           Product tracking by serial number
├── Site1.Master, NestedMasterPage1.master
├── Entity/                 EF model (Model1.edmx) and entity classes, template assets (Entity/web)
├── Web.config
└── packages.config
```

## Installation

Requirements: Windows, Visual Studio with the ASP.NET and web development workload, IIS Express, and SQL Server.

1. Clone the repository.
2. Create the SQL Server database used by the model. No schema script is included; see `Entity/Model1.edmx` for the expected tables.
3. Open `TeknikServis_Web1.sln`, restore NuGet packages and run with IIS Express.

## Configuration

Connection strings are in `TeknikServis_Web1/Web.config` and use local SQL Server with Windows integrated security (no credentials are stored in the repository). Check that the `initial catalog` matches your database name.

## Usage

Run the project from Visual Studio (F5). Use the contact form on the home page, and open `WebForm1.aspx` to search by serial number.

## Screenshots

No screenshots are included yet.

## Testing

The project has no automated tests.

## Future Improvements

- Validate input and show a confirmation after the contact form is submitted.
- Provide a database schema/seed script.
- Add automated tests.

## License

No license has been specified for this repository. The bundled front-end template is covered by its own license (see above).
