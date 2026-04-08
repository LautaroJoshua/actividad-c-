using System;

namespace promedioNotas
{
    class Program
    {
        static double calcularPromedio(double nota1, double nota2, double nota3) // Define un método llamado calcularPromedio que toma tres parámetros de tipo double (nota1, nota2, nota3) y devuelve un valor de tipo double.
        {
            double promedio; // Declara una variable promedio de tipo double.
            promedio = (nota1 + nota2 + nota3) / 3; // Calcula el promedio sumando las tres notas y dividiendo el resultado entre 3, y asigna el resultado a la variable promedio.
            return promedio; // Devuelve el valor del promedio calculado.
        }

        static double pedirNota(string mensaje) // Define un método llamado pedirNota que toma un parámetro de tipo string (mensaje) y devuelve un valor de tipo double.
        {
            double nota; // Declara una variable nota de tipo double.
            do // Inicia un bucle do-while que se ejecutará al menos una vez. Dentro del bucle, se muestra el mensaje proporcionado, se lee la entrada del usuario y se convierte a un valor de tipo double. Si la nota ingresada es menor que 0 o mayor que 10, se muestra un mensaje de error y el bucle se repite hasta que se ingrese una nota válida.
            {
                Console.WriteLine(mensaje); // Muestra el mensaje proporcionado al usuario.
                nota = Convert.ToDouble(Console.ReadLine()); // Lee la entrada del usuario, la convierte a un valor de tipo double y la asigna a la variable nota.
                if (nota < 0 || nota > 10) // Verifica si la nota ingresada es menor que 0 o mayor que 10. Si es así, muestra un mensaje de error indicando que la nota no es válida y solicita al usuario que intente nuevamente.
                {
                    Console.WriteLine("Error: no se puede ingresar esa nota, intente nuevamente."); // Muestra un mensaje de error indicando que la nota ingresada no es válida y solicita al usuario que intente nuevamente.
                }
            }
            while(nota < 0 || nota > 10);
            return nota;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese el nombre del estudiante:"); // Solicita al usuario que ingrese el nombre del estudiante y lo almacena en la variable 'nombre'.
            string nombre = Console.ReadLine(); // Lee la entrada del usuario y la asigna a la variable 'nombre'.

            double nota1 = pedirNota("Ingrese nota 1:");
    
            double nota2 = pedirNota("Ingrese nota 2:");

            double nota3 = pedirNota("Ingrese nota 3:");

            double promedio = calcularPromedio(nota1, nota2, nota3); // Llama al método calcularPromedio pasando las tres notas como argumentos y asigna el resultado a la variable 'promedio'.
        

            if (promedio >= 6) // Verifica si el promedio es mayor o igual a 6. Si es así, muestra un mensaje indicando que el estudiante está aprobado; de lo contrario, muestra un mensaje indicando que el estudiante está desaprobado.
            {
                Console.WriteLine("El estudiante esta aprobado"); // Muestra un mensaje indicando que el estudiante está aprobado.
            }else // Si el promedio es menor que 6, muestra un mensaje indicando que el estudiante está desaprobado.
            {
                Console.WriteLine("El estudiante esta desaprobado"); // Muestra un mensaje indicando que el estudiante está desaprobado.
            }

            Console.WriteLine($"El promedio del estudiante {nombre} es: {promedio:f2}"); // Muestra el promedio del estudiante con dos decimales utilizando interpolación de cadenas.
        }
    }
}



// Nombre y apellido: Orellana Lautaro
// Comision: C2
// Aula: 301