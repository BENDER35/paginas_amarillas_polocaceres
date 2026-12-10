# Guía Didáctica: Consulta de Contactos - Policía Local de Cáceres

## Introducción
Esta guía le explicará cómo usar el script para consultar los datos de contacto y las personas de referencia de la Policía Local de Cáceres. El script está disponible en dos versiones: una para Windows (.NET) y otra para Linux (Java).

## Objetivo
Facilitar el acceso a la información de contacto de la Policía Local de Cáceres para ciudadanos, medios de comunicación y entidades interesadas.

## ¿Para Quién Es?
- Ciudadanos que necesitan contactar con la policía local
- Medios de comunicación que requieren información oficial
- Entidades y organizaciones que trabajan con la policía
- Personas interesadas en las referencias de la policía local

## Instalación

### Versión Windows (.NET)
1. Verifique que tiene instalado .NET 8.0 o superior
   - Ejecute `dotnet --version` en el Símbolo del sistema
   - Si no tiene .NET, descárguelo e instálolo desde https://dotnet.microsoft.com/download
2. Clone este repositorio o descarga los archivos
3. Navegue al directorio del proyecto
4. Compile el proyecto: `dotnet build`
5. Ejecute el script: `dotnet run`

### Versión Linux (Java)
1. Verifique que tiene instalado Java 17 o superior
   - Ejecute `java -version` en la terminal
   - Si no tiene Java, descárguelo e instálolo desde https://adoptium.net/
2. Clone este repositorio o descarga los archivos
3. Navegue al directorio del proyecto
4. Compile: `javac Main.java`
5. Ejecute: `java Main`

## Uso Básico

### Ver Todos los Contactos
Para mostrar todos los datos de contacto disponibles:

**Windows:** `dotnet run -- --all`
**Linux:** `java Main` (mostrará todos los contactos automáticamente)

### Búsqueda por Nombre o Tipo
Para buscar contactos específicos:

**Windows:** `dotnet run -- -b <termino>`
Ejemplo: `dotnet run -- -b Jefe` (buscará "Jefe de Patrulla")

**Linux:** El script buscará automáticamente al iniciar

### Búsqueda por Email
Para encontrar un contacto específico por su email:

**Windows:** `dotnet run -- -e <email>`
Ejemplo: `dotnet run -- -e pollocal@caceres.es`

### Búsqueda por Tipo
Para filtrar por tipo de entidad:

**Windows:** `dotnet run -- -t <tipo>`
Ejemplo: `dotnet run -- -t Oficina` (buscará oficinas)

## Parámetros Disponibles

| Parámetro | Descripción | Ejemplo |
|-----------|-------------|---------|
| `-a, --all` | Muestra todos los contactos | `dotnet run -- -a` |
| `-b, --buscar` | Busca por nombre o descripción | `dotnet run -- -b patrulla` |
| `-e, --email` | Busca por dirección email | `dotnet run -- -e @caceres.es` |
| `-t, --tipo` | Busca por tipo de entidad | `dotnet run -- -t Juvenil` |
| `-h, --ayuda` | Muestra ayuda y parámetros | `dotnet run -- -h` |

## Estructura de Datos

El script contiene la siguiente información de la Policía Local de Cáceres:

1. **Policía Local de Cáceres** (Oficina principal)
   - Teléfono: 600 123 456
   - Email: pollocal@caceres.es

2. **Jefe de Patrulla** (Comandancia)
   - Teléfono: 600 789 012
   - Email: jefe@pollocalcaceres.es

3. **Oficina de Atención Ciudadana** (Atención al público)
   - Teléfono: 927 123 456
   - Email: atencion@caceres.es

4. **Emergencias** (Emergencias generales)
   - Teléfono: 112
   - Email: 112@español.es

5. **Tráfico y Vialidad** (Control de tráfico)
   - Teléfono: 600 345 678
   - Email: traffic@pollocalcaceres.es

6. **Unidad de Policía Juvenil** (Atención a menores)
   - Teléfono: 600 901 234
   - Email: juvenil@pollocalcaceres.es

## Personalización

### Añadir Nuevos Contactos

#### Versión .NET (Windows)
Abra el archivo `Program.cs` y añada nuevos objetos a la lista `contactos`:

```csharp
new Contacto("Nueva Entidad", "912 345 678", "nueva@email.es", "Tipo de entidad")
```

#### Versión Java (Linux)
Abra el archivo `Main.java` y añada nuevos registros al array `contactos`:

```java
String[][] contactos = {
    // ... contactos existentes ...
    {"Nueva Entidad", "912 345 678", "nueva@email.es", "Tipo de entidad"}
};
```

## Solución de Problemas

### Errores Comunes

1. **'dotnet no se reconoce como un comando interno o externo'**
   - Solución: Asegúrese de que .NET está instalado y agregado al PATH del sistema

2. **'java no se reconoce como un comando'**
   - Solución: Verifique que Java JDK está instalado y el PATH incluye la carpeta bin de Java

3. **No se muestran los contactos**
   - Solución: Verifique que el proyecto se compiló correctamente y intente ejecutar nuevamente

4. **Errores de búsqueda**
   - Solución: Los términos de búsqueda no distinguen mayúsculas/minúsculas, pero deben coincidir parcialmente

### Contacto de Soporte
Si tiene problemas con el script, verifique que cumple con los requisitos del sistema e intente nuevamente. Para problemas técnicos adicionales, consulte la sección de Problemas del repositorio.

## Consideraciones Éticas y de Privacidad

- Los datos mostrados son públicos y corresponden a la Policía Local de Cáceres
- El script no recopila ni almacena datos personales de ciudadanos
- Utilice esta información solo para fines legítimos y relacionados con la seguridad ciudadana
- Respete la privacidad y el uso apropiado de la información de contacto