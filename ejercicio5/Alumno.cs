using System;
using System.Collections.Generic;
using System.Text;

namespace ejercicio5
{
    public class Alumno
    {
        //Atributos 

        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public int Nota { get; set; }

        // Constructor
        public Alumno(string nombre, string apellido, DateTime fecha, int nota)
        {
            Nombre = nombre;
            Apellido = apellido;
            FechaNacimiento = fecha;
            Nota = nota;
        }
    }
}
