using System;
using System.Collections.Generic;
using System.Text;

namespace Examen.Back
{
    public class Alumno : Persona
    {
        public string Materia { get; set; }

        public override void MostrarInformacion()
        {
            base.MostrarInformacion();
            Console.WriteLine($"Materia: {Materia}");
        }
    }
}
