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

---

## Legal notice

- **Unofficial nature:** This is a citizen, information-only initiative, with no affiliation to the administration, body or company whose data are collected here. It is not an official service or processing channel.
- **Accuracy and updates:** The data come from public, official sources where stated, but may contain errors or become outdated without prior notice. Always verify the information at the official source before any official or relevant use.
- **Personal data:** Only public contact data are included (public offices, switchboard/service phone numbers and institutional websites). If you are an affected person and wish to request correction, updating or deletion of your data, please open an issue in this repository or contact the project owner. Processing complies with Regulation (EU) 2016/679 (GDPR) and Spanish Organic Law 3/2018 (LOPDGDD).
- **Intellectual property and reuse:** The code is distributed under the licence stated in `LICENSE`, if any. Third-party data and content belong to their respective owners and must be reused in accordance with the terms published by each source (for example, open data terms or the ODbL licence where applicable).
- **Liability:** The author is not liable for how the information is used, for damage arising from decisions based on it, or for the content of linked sites. Using this project implies acceptance of this notice.
- **Emergencies and submitting CVs:** Do not use the phone numbers, email addresses or postal addresses in this directory for emergencies or to send your CV to the human resources department of any body or company listed here. In an emergency call 112 or contact the relevant official service directly, and to submit your CV use only the official employment channels of each body or company. This project is only an information directory and is not an official channel for assistance, processing or staff recruitment.

<!-- email-linkedin-v1.1.0 -->
## Search by email and LinkedIn (v1.1.0, 2026-12-13)

Every database in this series supports searching by email address and by LinkedIn account. Common dependency-free tool:

```bash
python3 buscar_contactos.py --email text
python3 buscar_contactos.py --linkedin company
python3 buscar_contactos.py --con-email
python3 buscar_contactos.py --con-linkedin
```

The `email_verificacion` column shows each email's status (`ok_mx`, `sintaxis_ok_sin_mx`, `sintaxis_invalida`, `sin_correo_publicado`) and the `linkedin` column holds the verified corporate page when one exists. Per-repository detail: `VERIFICACION_EMAIL_LINKEDIN_2026-12-13.md`.
