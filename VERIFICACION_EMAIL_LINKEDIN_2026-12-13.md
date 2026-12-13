# Verificación email + LinkedIn — paginas_amarillas_polocaceres (v1.1.0, 2026-12-13)

Actualización masiva de la serie `paginas_amarillas_*`: búsqueda por correo y LinkedIn, verificación de correos e importación desde `sc_env_can (open)/enviados.json`.

- LinkedIn corporativo asignado: `(ninguno verificado)`
- Filas con LinkedIn tras la actualización: 0
- Correos con MX correcto en esta pasada: 4
- Correos importados desde enviados.json: 4

## Importados desde enviados.json

- `congresos@ayto-caceres.es`
- `dpd@ayto-caceres.es`
- `imj@ayto-caceres.es`
- `informacion@ayto-caceres.es`

## Ficheros de datos

- CSV `datos/contactos.csv`: 5 filas, 0 con LinkedIn

## Avisos

- Unico repo poloc* sin JSON de contacto embebido. Base minima Policia Local de Caceres sin correo propio publicado; se importan los correos @ayto-caceres.es de enviados.json (contacto municipal general, confirmar titularidad).

## Idiomas de documentación

- es: `docs/README_ES.md`
- en: `docs/README_EN.md`
- eu: `docs/README_EU.md`
- ast: `README.ast.md`

## Búsqueda por correo / LinkedIn

```bash
python3 buscar_contactos.py --email texto
python3 buscar_contactos.py --linkedin empresa
python3 buscar_contactos.py --con-email
python3 buscar_contactos.py --con-linkedin
```


Nota: `email_verificacion` = `ok_mx` (sintaxis + MX), `sintaxis_ok_sin_mx`, `sintaxis_invalida` o `sin_correo_publicado`. La titularidad de los correos importados desde enviados.json se infiere del localpart/dominio y debe confirmarse en la fuente oficial. No se han añadido perfiles personales de LinkedIn sin verificación concluyente.
