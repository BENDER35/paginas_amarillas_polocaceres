public class Main {
    public static void main(String[] args) {
        System.out.println("Aplicación para buscar datos de contacto y personas de referencia de la Policía Local de Cáceres");
        System.out.println("Versión Java para Linux");
        
        // Datos de ejemplo de la Policía Local de Cáceres
        String[][] contactos = {
            {"Policía Local de Cáceres", "600 123 456", "pollocal@caceres.es"},
            {"Jefe de Patrulla", "600 789 012", "jefe@pollocalcaceres.es"},
            {"Oficina de Atención Ciudadana", "927 123 456", "atencion@caceres.es"},
            {"Emergencias", "112", "112@español.es"}
        };
        
        for (String[] contacto : contactos) {
            System.out.println("-----------------------------");
            System.out.println("Entidad: " + contacto[0]);
            System.out.println("Teléfono: " + contacto[1]);
            System.out.println("Email: " + contacto[2]);
            System.out.println("-----------------------------");
        }
    }
}
