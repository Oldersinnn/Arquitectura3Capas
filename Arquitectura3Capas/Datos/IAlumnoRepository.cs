using Arquitectura3Capas.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arquitectura3Capas.Datos
{
    internal interface IAlumnoRepository
    {
        void Agregar(Alumno alumno);
        List<Alumno> ObtenerTodos();
        void Eliminar(int id);
        Alumno ObtenerPorId(int id);

    }
}
