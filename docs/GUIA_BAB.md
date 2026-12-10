# Didáctiga: Contactos baxa - Policía Local de Caceres

## Introducción
Esta guía va explicar como usar'l script pa consultar datos de contactu y personaxes de referencia de la Policía Local de Caceres. El script ta disponible en dós versiones: una pa Windows (.NET) y otra pa Linux (Java).

## Objetivu
Facilitar acceso a la información de contactu de la Policía Local de Caceres pa ciudadanos, medios de comunicación y entitáes interesaes.

## ¿Pa Quién Ye?
- Ciudadanos que necesiten kontaktar cola policía local
- Medios de comunicación qu'enxestionen información oficial
- Entitáes y organizacionea trabayar cola policía
- Persones interesantes pol referentes de la policía local

## Instalación

### Windows (.NET avéntaxe)
1. Ikusi .NET 8.0 o nochera instalada
   - Símbolu del sistemu en `dotnet --version` idatzitako
   - .NET duenik ez badu, baxa e instalala de https://dotnet.microsoft.com/download
2. Repokopiatu o baxar el repositoriu
3. Direutoriu del proyeutu nabrartu
4. Compilar el proyeutu: `dotnet build`
5. Executar'l script: `dotnet run`

### Linux (Java avéntaxe)
1. Ikusi Java 17 o nochera instalada
   - Terminal en `java -version` idatzitako
   - Java duenik ez badu, baxa e instalala de https://adoptium.net/
2. Repokopiatu o baxar el repositoriu
3. Direutoriu del proyeytu nabrartu
4. Compilar: `javac Main.java`
5. Executar: `java Main`

## Usu Básico

### Ver toos los Contactos
Pa tolos los datos de contactu disponibles muestra:

**Windows:** `dotnet run -- --all`
**Linux:** `java Main` (mostrará tolos contactos automáticamente)

### Búsqueda pol Nomu o Tipu
Contactos definiticos busca:

**Windows:** `dotnet run -- -b <termino>`
Adibía: `dotnet run -- -b Jefe` ("Jefe de Patrulla" busca)

**Linux:** Scripta aurrera busca

### Búsqueda pol Email
Email definitu pol kontaktu busca:

**Windows:** `dotnet run -- -e <email>`
Adibía: `dotnet run -- -e pollocal@caceres.es`

### Búsqueda pol Tipu
Entitate tipu pol filtra:

**Windows:** `dotnet run -- -t <tipo>`
Adibía: `dotnet run -- -t Oficina` (oficina busca)

## Parametros Disponibles

| Parámetro | Descripción | Adibía |
|-----------|-------------|--------|
| `-a, --all` | tolos los contactos muestra | `dotnet run -- -a` |
| `-b, --buscar` | pol nomo o descripción busca | `dotnet run -- -b patrulla` |
| `-e, --email` | pol email busca | `dotnet run -- -e @caceres.es` |
| `-t, --tipo` | pol tipu busca | `dotnet run -- -t Juvenil` |
| `-h, --ayuda` | ayuda muestra y parametros | `dotnet run -- -h` |

## Estructura de Datos

La Policía Local de Caceres datos siguiente contiene:

1. **Policía Local de Caceres** (Oficina principal)
   - Teléfono: 600 123 456
   - Email: pollocal@caceres.es

2. **Jefe de Patrulla** (Comandancia)
   - Teléfono: 600 789 012
   - Email: jefe@pollocalcaceres.es

3. **Oficina de Atención Ciudadana** (Atención al públicu)
   - Teléfono: 927 123 456
   - Email: atencion@caceres.es

4. **Emergencies** (Emerxencias generals)
   - Teléfono: 112
   - Email: 112@español.es

5. **Tráfico y Vialidia** (Control de traficu)
   - Teléfono: 600 345 678
   - Email: traffic@pollocalcaceres.es

6. **Unidad de Policía Juvenil** (Atención a menores)
   - Teléfono: 600 901 234
   - Email: juvenil@pollocalcaceres.es

## Personalización

### Nuevos Contactos Añadiendo

#### .NET avéntaxe (Windows)
`Program.cs` fitxer irekit y `contactos` zerrendón orríos sartu:

```csharp
new Contacto("Nueva Entidá", "912 345 678", "nueva@email.es", "Entidá tipu")
```

#### Java avéntaxe (Linux)
`Main.java` fitxer irekit y `contactos` zerrendón orrik kanpaí sartu:

```java
String[][] contactos = {
    // ... contactos existentes ...
    {"Nueva Entidá", "912 345 678", "nueva@email.es", "Entidá tipu"}
};
```

## Solución de Problemas

### Errores Frequentes

1. **'dotnet txapelketik ezatzik ez da buruz gainetik'**
   - Solu-apur: Ikus .NET sistemá egerretik ditugabea irudik y sistema PATH-até ra itxaron

2. **'java txapelketik ezatzik ez da buruz gainetik'**
   - Solu-apur: Konstatatu Java JDK instaláu dasein o non, y PATH y incluye la carpeta bin de Java

3. **Kontactos ensin enseñar**
   - Solu-apur: Proyeutu korrecto kompiláu ye definitáu y otra vegada executar

4. **Búsqueda errores**
   - Solu-apur: Términos de búsqueda ye mayúsculas/minúsculas no distingue, pero pa parte coinciden debe

### Gain Eskerikaketa
Scripta issuesekinberdina ye gabeso zaine, systemen requisitos ye cumpla y otra vegada pruebe. Problemas técnicos adicionales del repositorio y Problems section revise.

## Étika Ezkatariek y Privadidá

- Mostrao datos y publica Policía Local de Caceres menpe ye
- Scripta personal data recueke o almacene ye non
- Bestientemente la información yotiana security related propósitos para usarse
- Privadidá y apropiáu contactu data ye usase