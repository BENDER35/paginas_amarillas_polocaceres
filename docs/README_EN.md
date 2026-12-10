# Contact Query - Policía Local de Cáceres

## Description
Script to search for contact data and reference persons of the Policía Local de Cáceres.

## Available Versions
- **Windows**: .NET (C#) application
- **Linux**: Java application

## Installation and Usage

### Windows (.NET Version)
1. Ensure .NET 8.0 or higher is installed
2. Clone or download the repository
3. Run: `dotnet run -- -a` to view all contacts
4. Or use search parameters:
   - `-b <term>`: Search by name or type
   - `-e <email>`: Search by email
   - `-t <type>`: Search by type

### Linux (Java Version)
1. Ensure Java 17 or higher is installed
2. Clone or download the repository
3. Compile: `javac Main.java`
4. Run: `java Main`
5. Or use search parameters (interactive mode)

## Command-Line Parameters
- `-a, --all`: Show all contacts
- `-b, --search`: Search by name/description
- `-e, --email`: Search by email
- `-t, --type`: Search by type
- `-h, --help`: Show this help

## Included Data

- Local Police of Cáceres — Headquarters (Avda. Ferrocarril s/n, 10005 Cáceres): 927 629 055
- Local Police of Cáceres — Urgencies: 092
- Local Police of Cáceres — Headquarters Fax: 927 240 141
- Emergencies: 112

Source: https://www.ayto-caceres.es/ciudadania/policia-local/ (no email published on the official source; no invented data).
