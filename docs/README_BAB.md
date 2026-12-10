# Policia Local de Caceres contactos baxada

Descripción
Script pa buscar datos de contactu y personaxes de referencia de la Policía Local de Caceres.

Bersiones disponibles
- **Windows**: .NET (C#) aplicación
- **Linux**: Java aplicación

Instalación y uséu

### Windows (.NET avéntaxe)
1. Asurir .NET 8.0 o nochera instalada
2. Clonar o baxar el repositoriu
3. Executar: `dotnet run -- -a` pa ver toos los contactos
4. O con parámetros de busca:
   - `-b <termino>`: Buscar pol nomu o tipu
   - `-e <email>`: Buscar pol email
   - `-t <tipo>`: Buscar pol tipu

### Linux (Java avéntaxe)
1. Asurir Java 17 o nochera instalada
2. Clonar o baxar el repositoriu
3. Compilar: `javac Main.java`
4. Executar: `java Main`
5. O con parámetros de busca (modu interactivu)

Paramámetros de llinia de comandu
- `-a, --all`: Mostrar toos los contactos
- `-b, --buscar`: Buscar pol nomu o descripción
- `-e, --email`: Buscar pol email
- `-t, --tipo`: Buscar pol tipu
- `-h, --ayuda`: Mostrar esta ayuda

Datos incluéntos
- Policía Local de Caceres (Oficina principal)
- Jefe de Patrulla (Comandancia)
- Oficina de Atención Ciudadana (Atención al públicu)
- Emergencies (Emerxencias generals)
- Tráfico y Vialidia (Control de traficu)
- Unidad de Policía Juvenil (Atención a menores)