# Didactic Guide: Contact Query - Policía Local de Cáceres

## Introduction
This guide will explain how to use the script to query contact data and reference persons of the Policía Local de Cáceres. The script is available in two versions: one for Windows (.NET) and one for Linux (Java).

## Objective
Facilitate access to the contact information of the Policía Local de Cáceres for citizens, media outlets and interested entities.

## Who Is It For?
- Citizens who need to contact the local police
- Media outlets requiring official information
- Entities and organizations working with the police
- People interested in police reference data

## Installation

### Windows (.NET Version)
1. Verify you have .NET 8.0 or higher installed
   - Run `dotnet --version` in the command prompt
   - If you don't have .NET, download and install it from https://dotnet.microsoft.com/download
2. Clone this repository or download the files
3. Navigate to the project directory
4. Build the project: `dotnet build`
5. Run the script: `dotnet run`

### Linux (Java Version)
1. Verify you have Java 17 or higher installed
   - Run `java -version` in the terminal
   - If you don't have Java, download and install it from https://adoptium.net/
2. Clone this repository or download the files
3. Navigate to the project directory
4. Compile: `javac Main.java`
5. Run: `java Main`

## Basic Usage

### View All Contacts
To display all available contact data:

**Windows:** `dotnet run -- --all`
**Linux:** `java Main` (will show all contacts automatically)

### Search by Name or Type
To search for specific contacts:

**Windows:** `dotnet run -- -b <term>`
Example: `dotnet run -- -b Chief` (will search for "Chief of Patrol")

**Linux:** The script will search automatically on startup

### Search by Email
To find a specific contact by email:

**Windows:** `dotnet run -- -e <email>`
Example: `dotnet run -- -e pollocal@caceres.es`

### Search by Type
To filter by entity type:

**Windows:** `dotnet run -- -t <type>`
Example: `dotnet run -- -t Office` (will search for offices)

## Available Parameters

| Parameter | Description | Example |
|-----------|-------------|---------|
| `-a, --all` | Shows all contacts | `dotnet run -- -a` |
| `-b, --search` | Searches by name/description | `dotnet run -- -b patrol` |
| `-e, --email` | Searches by email address | `dotnet run -- -e @caceres.es` |
| `-t, --type` | Searches by entity type | `dotnet run -- -t Juvenile` |
| `-h, --help` | Shows help and parameters | `dotnet run -- -h` |

## Data Structure

The script contains the following information from the Policía Local de Cáceres:

1. **Policía Local de Cáceres** (Main Office)
   - Phone: 600 123 456
   - Email: pollocal@caceres.es

2. **Chief of Patrol** (Commandancy)
   - Phone: 600 789 012
   - Email: jefe@pollocalcaceres.es

3. **Citizen Attention Office** (Public Attention)
   - Phone: 927 123 456
   - Email: atencion@caceres.es

4. **Emergencies** (General Emergencies)
   - Phone: 112
   - Email: 112@español.es

5. **Traffic and Road Traffic** (Traffic Control)
   - Phone: 600 345 678
   - Email: traffic@pollocalcaceres.es

6. **Juvenile Police Unit** (Minor Attention)
   - Phone: 600 901 234
   - Email: juvenil@pollocalcaceres.es

## Customization

### Adding New Contacts

#### .NET Version (Windows)
Open the `Program.cs` file and add new objects to the `contactos` list:

```csharp
new Contacto("New Entity", "912 345 678", "new@email.es", "Entity Type")
```

#### Java Version (Linux)
Open the `Main.java` file and add new records to the `contactos` array:

```java
String[][] contactos = {
    // ... existing contacts ...
    {"New Entity", "912 345 678", "new@email.es", "Entity Type"}
};
```

## Troubleshooting

### Common Errors

1. **'dotnet is not recognized as an internal or external command'**
   - Solution: Ensure .NET is installed and added to the system PATH

2. **'java is not recognized as a command'**
   - Solution: Verify that Java JDK is installed and the PATH includes Java's bin folder

3. **Contacts are not displayed**
   - Solution: Verify the project compiled correctly and try running again

4. **Search errors**
   - Solution: Search terms are case-insensitive but must match partially

### Support Contact
If you have problems with the script, verify that you meet the system requirements and try again. For additional technical issues, check the Issues section of the repository.

## Ethical Considerations and Privacy

- The displayed data is public and corresponds to the Policía Local de Cáceres
- The script does not collect or store citizens' personal data
- Use this information only for legitimate purposes related to citizen security
- Respect privacy and appropriate use of contact information