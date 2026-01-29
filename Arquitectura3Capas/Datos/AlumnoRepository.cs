using Arquitectura3Capas.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arquitectura3Capas.Datos
{
    internal class AlumnoRepository : IAlumnoRepository
    {
        private static List<Alumno> _db = new List<Alumno>();

        public void Agregar(Alumno alumno) => _db.Add(alumno);
        public List<Alumno> ObtenerTodos() => _db;
        public Alumno ObtenerPorId(int id) => _db.FirstOrDefault(a => a.Id == id);
        public void Eliminar(int id) => _db.RemoveAll(a => a.Id == id);
    }
}
