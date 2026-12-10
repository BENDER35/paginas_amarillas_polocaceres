# Polizia Local de Cáceres kontakten bilaketa

Deskribapen txertatu
Policía Local de Cáceres kontaktuek eta jaurtziarien data-taldeak bilatzeko script.

Available bersionak
- **Windows**: .NET (C#) aplikazio bat
- **Linux**: Java aplikazioa

Pasahardien eta erabiltzen bigarrenak

### Windows (.NET banak)
1. .NET 8.0 edo handiagoa instalatua egon behar da
2. Repokopiatu edo desken bakar Rikodegoak
3.Jolastu: `dotnet run -- -a` kontaktu guztiak ikusteko
4. Orez, bilaketa parametroak erabilera:
   - `-b <term>`: Izena edo tipolako bilbetea
   - `-e <email>`: Email-ari bilbetea
   - `-t <type>`: Tipolako bilbetea

### Linux (Java banak)
1. Java 17 edo handiagoa instalatua egon behar da
2. Repokopiatu edo desken bakar Rikodegoak
3. Kompiltatu: `javac Main.java`
4. Erakutsi: `java Main`
5. Orez, bilaketa parametroak erabilera (interaktibo moduan)

Liniaren airean azalpen parametroak
- `-a, --all`: guztien kontakti bikatzeko
- `-b, --search`: Izena/deskripzioan bilbetea
- `-e, --email`: Email-ari bilbetea
- `-t, --type`: Tipolako bilbetea
- `-h, --help`: Datu hau ikustea

Iraketen data-batea
- Policía Local de Cáceres (Ofizina lehenengoak)
- Jefe de Patrulla (Komandanzia)
- Oficina de Atención Ciudadana (Publicoaren atentiona)
- Emergencies (Generikoak emergenzietan)
- Tráfico y Vialidad (Boulevarderako kontrolua)
- Unidad de Policía Juvenil (Menor-atención)