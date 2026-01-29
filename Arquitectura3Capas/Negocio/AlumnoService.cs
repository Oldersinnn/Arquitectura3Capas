using Arquitectura3Capas.Datos;
using Arquitectura3Capas.Modelo;
using System.Collections.Generic;
using System.Linq;

namespace Arquitectura3Capas.Negocio
{
    public class AlumnoService
    {
        private readonly IAlumnoRepository _repository;

        public AlumnoService()
        {
            _repository = new AlumnoRepository();
        }

        public string RegistrarAlumno(Alumno alumno)
        {
            // 1. Validación: Campos en blanco
            if (string.IsNullOrWhiteSpace(alumno.Nombre) || string.IsNullOrWhiteSpace(alumno.Correo))
            {
                return "Error: El nombre y el correo son obligatorios.";
            }

            if (alumno.Id <= 0)
            {
                return "Error: El ID debe ser un número positivo.";
            }

            // 2. Validación: ID Duplicado
            var existente = _repository.ObtenerPorId(alumno.Id);
            if (existente != null)
            {
                return $"Error: Ya existe un alumno con el ID {alumno.Id}.";
            }

            // Si pasa las validaciones, se guarda
            _repository.Agregar(alumno);
            return "Alumno registrado exitosamente.";
        }

        public List<Alumno> ListarAlumnos() => _repository.ObtenerTodos();

        public bool DarDeBaja(int id)
        {
            if (_repository.ObtenerPorId(id) == null) return false;
            _repository.Eliminar(id);
            return true;
        }

        public bool Actualizar(Alumno alumno)
        {
            var existente = _repository.ObtenerPorId(alumno.Id);
            if (existente == null) return false;

            // Validar campos en blanco también al modificar
            if (string.IsNullOrWhiteSpace(alumno.Nombre) || string.IsNullOrWhiteSpace(alumno.Correo))
                return false;

            _repository.Eliminar(alumno.Id);
            _repository.Agregar(alumno);
            return true;
        }
        public Alumno BuscarPorId(int id)
        {
            // Regla: No buscamos IDs negativos
            if (id <= 0) return null;

            return _repository.ObtenerPorId(id);
        }
    }
}