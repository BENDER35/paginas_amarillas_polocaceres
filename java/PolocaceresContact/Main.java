public class Main {
    public static void main(String[] args) {
        System.out.println("Aplicación para buscar datos de contacto y personas de referencia de la Policía Local de Cáceres");
        System.out.println("Versión Java para Linux");
        
        // Datos verificados en la fuente oficial: https://www.ayto-caceres.es/ciudadania/policia-local/
        String[][] contactos = {
            {"Policía Local de Cáceres — Jefatura (Avda. Ferrocarril s/n, 10005 Cáceres)", "927 629 055", ""},
            {"Policía Local de Cáceres — Urgencias", "092", ""},
            {"Policía Local de Cáceres — Fax de la Jefatura", "927 240 141", ""},
            {"Emergencias", "112", ""}
        };
        
        for (String[] contacto : contactos) {
            System.out.println("-----------------------------");
            System.out.println("Entidad: " + contacto[0]);
            System.out.println("Teléfono: " + contacto[1]);
            System.out.println("Email: " + (contacto[2].isEmpty() ? "(sin publicar en la fuente oficial)" : contacto[2]));
            System.out.println("-----------------------------");
        }
    }
}
