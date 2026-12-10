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
Adibía: `dotnet run -- -e texto-a-buscar`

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

El script contién los datos siguientes verificaos na fonte oficial (https://www.ayto-caceres.es/ciudadania/policia-local/):

1. **Policía Local de Cáceres — Xefatura** (Avda. Ferrocarril s/n, 10005 Cáceres)
   - Teléfonu: 927 629 055
   - E-mail: (ensin publicar na fonte oficial)
2. **Policía Local de Cáceres — Urxencies**
   - Teléfonu: 092
   - E-mail: (ensin publicar na fonte oficial)
3. **Policía Local de Cáceres — Fax de la Xefatura**
   - Teléfonu: 927 240 141
   - E-mail: (ensin publicar na fonte oficial)
4. **Emerxencies**
   - Teléfonu: 112
   - E-mail: (ensin publicar na fonte oficial)

> Ensin nomes nin teléfonos inventaos: solo consten los datos publicaos pol Ayuntamientu de Cáceres.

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