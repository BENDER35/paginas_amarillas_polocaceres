# Didaktik Mapa: Polizia Local de Cáceres kontakten bilaketa

## Ilerkatzapi
Hona bereziki scripta erabiltzen ne'e Police Local de Cáceres kontaktuek eta jaurtziarien data-taldeak bilatzeko. Scripta bigarrenak daude: Windows bakarentzat (.NET) eta Linuxan (Java).

## Objektiboa
Policía Local de Cáceres kontakt informationa kイ易an ematea udalerailarentzat, media-kontsumoak eta interesatutako entitatei.

## Zehoa?
- Udaleak polisia localra kontsatu nahi duenak
- Ofisi-also mailak ohialdeko informazioa behar duenak
- Polisiaekin erlazionatutako entitate eta organizazioak
- Polizia jaurtzearen data interesemeenak

## Pasahatsa

### Windows (.NET banak)
1.Ikusi .NET 8.0 edo handiagoa instalatuta dagoenala
   - Sisteman symbolikoan `dotnet --version` idatzitako
   - .NET duenik ez badu, ixtepena eta instalatu https://dotnet.microsoft.com/bash-es
2. Repokopiatu edo desken bakar Rikodegoak
3. Proiektu irekitaren inguruan naberatu
4. Proiektua kompilatu: `dotnet build`
5. Scripta irakurri: `dotnet run`

### Linux (Java banak)
1. Ikusi Java 17 edo handiagoa instalatuta dagoenala
   - Terminalan `java -version` idatzitako
   - Java duenik ez badu, ixtepena eta instalatu https://adoptium.net/bash-es
2. Repokopiatu edo desken bakar Rikodegoak
3. Proiektu irekitaren inguruan naberatu
4. Kompiltatu: `javac Main.java`
5. Erakutsi: `java Main`

## Egunerarikortasun Batekoa

### Gizarte guztien Kontaktu Ikustea
Izkaidatutako luketen orduen datu guztiak erakutsi nahi bada:

**Windows:** `dotnet run -- --all`
**Linux:** `java Main` (gizarte guztiak aurrera ikustuko ditut)

### Izena edo Tipolako Bilaketa
Aurrean definitutako kontaktuek bilatzea:

**Windows:** `dotnet run -- -b <term>`
Adibidea: `dotnet run -- -b Jefe` ("Jefe de Patrulla" bilatuko du)

**Linux:** Scripta aurrera bilaketa egin dut

### Email-ari Bilaketa
Email oso oso definitutako kontaktu bilatzea:

**Windows:** `dotnet run -- -e <email>`
Adibidea: `dotnet run -- -e pollocal@caceres.es`

### Tipolako Bilaketa
Entitate tipolako filtroa baliozari:

**Windows:** `dotnet run -- -t <type>`
Adibidea: `dotnet run -- -t Office` (ofizinetik bilatuko du)

## Parametroak Oztaindak

| Parametroa | Deskripzioa | Adibidea |
|------------|-------------|----------|
| `-a, --all` | Gizarte guztien kontaktu kixa | `dotnet run -- -a` |
| `-b, --search` | Izena/deskripzioan bilaketa | `dotnet run -- -b patrol` |
| `-e, --email` | Email-ak bilaketa | `dotnet run -- -e @caceres.es` |
| `-t, --type` | Entitate tipolako bilaketa | `dotnet run -- -t Juvenile` |
| `-h, --help` | Datuak eta parametrok muestra | `dotnet run -- -h` |

## Daten Erakuntza

Scripta Police Local de Cáceres menpe data presentatzen du:

1. **Policía Local de Cáceres** (Ofizina lehenengoak)
   - Tel.: 600 123 456
   - Email: pollocal@caceres.es

2. **Jefe de Patrulla** (Komandanzia)
   - Tel.: 600 789 012
   - Email: jefe@pollocalcaceres.es

3. **Oficina de Atención Ciudadana** (Publicoaren atentiona)
   - Tel.: 927 123 456
   - Email: atencion@caceres.es

4. **Emergencies** (Generikoak emergenzietan)
   - Tel.: 112
   - Email: 112@español.es

5. **Tráfico y Vialidad** (Boulevarderako kontrolua)
   - Tel.: 600 345 678
   - Email: traffic@pollocalcaceres.es

6. **Unidad de Policía Juvenil** (Menor-atention)
   - Tel.: 600 901 234
   - Email: juvenil@pollocalcaceres.es

## Personalizazioa

### Bai Galdetan Agertzen Den Kontaktuek

#### .NET banak (Windows)
`Program.cs` fitxategi irekit eta `contactos` zerrendotan orriak sartu:

```csharp
new Contacto("Nueva Entidad", "912 345 678", "nueva@email.es", "Entitate tipoa")
```

#### Java banak (Linux)
`Main.java` fitxategi irekit eta `contactos` zerrendan orrik kanpaiak sartu:

```java
String[][] contactos = {
    // ... emaitza asko ...
    {"Nueva Entidad", "912 345 678", "nueva@email.es", "Entitate tipoa"}
};
```

## Sapaturienak

### Oharrak Ekialdekoak

1. **'dotnet txapelketik ezatzik ez da buruz gainetik'}
   - Solu-apur: Ikus .NET sistemaren egerretik ditugabea irudik eta sistema PATH-atetara itxaron

2. **'java txapelketik ezatzik ez da buruz gainetik'}
   - Solu-apur: Konstatatu Java JDK instalatuta dagoen ala ez, eta Java bin kartela PATH itxaten dugunala

3. **Kontaktuek erakutsi ez ditut**
   - Solu-apur: Proiektua korrektoan kompilatu izan definitean eta abesti jarraian iruitako

4. **Bilaketa erroreak**
   - Solu-apur: Bilaketa terminoak ez dute ordezkatzeko gaitasunekin batera, beti partziala bikezkutsu dute

### Gain Eskerikaketa
Scripta issuesekinberdina izanik gabeko zailan, systemaren gaixteko gaixteko ikusi eta abesti berriz. Repositorio-aren Issues section-a esteka teknikoa esteka estalierik gabeko problemak balitetako.

## Etikarapen Ezkatariek eta Privategatik

- Erakutsi den data publiko deskribatzen da Police Local de Cáceres menpe arte
- Scripta personal data konsorte edo biltzearen ez du recueak
- Bestetik nola ikasketak emateko, seguritate jaialdenehigarapenarekin erlazionatuta erabiltzen jarri
- Privategatik eta kontaktu data appropriategatik ozurtatu