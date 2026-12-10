# Consulta de Contactos - Policía Local de Cáceres

## Descripción
Script que permite buscar datos de contacto y personas de referencia de la Policía Local de Cáceres.

## Versiones Disponibles
- **Windows**: Aplicación en .NET (C#)
- **Linux**: Aplicación en Java

## Instalación y Uso

### Versión Windows (.NET)
1. Asegúrate de tener .NET 8.0 o superior instalado
2. Clona o descarga el repositorio
3. Ejecuta: `dotnet run -- -a` para ver todos los contactos
4. O usa los parámetros de búsqueda:
   - `-b <termino>`: Buscar por nombre o tipo
   - `-e <email>`: Buscar por email
   - `-t <tipo>`: Buscar por tipo

### Versión Linux (Java)
1. Asegúrate de tener Java 17 o superior instalado
2. Clona o descarga el repositorio
3. Compila: `javac Main.java`
4. Ejecuta: `java Main`
5. O usa los parámetros de búsqueda (modo interactivo)

## Parámetros de Línea de Comandos
- `-a, --all`: Mostrar todos los contactos
- `-b, --buscar`: Buscar por nombre o descripción
- `-e, --email`: Buscar por email
- `-t, --tipo`: Buscar por tipo
- `-h, --ayuda`: Mostrar esta ayuda

## Datos Incluidos

- Policía Local de Cáceres — Jefatura (Avda. Ferrocarril s/n, 10005 Cáceres): 927 629 055
- Policía Local de Cáceres — Urgencias: 092
- Policía Local de Cáceres — Fax de la Jefatura: 927 240 141
- Emergencias: 112

Fuente: https://www.ayto-caceres.es/ciudadania/policia-local/ (sin email publicado en la fuente oficial; sin datos inventados).
