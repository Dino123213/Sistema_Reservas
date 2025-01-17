using SistemaReservas.Server.src.Application.Interfaces.Services



using SistemaReservas.Server.src.Domain.Entities


using System;
using System.Collections.Generic;
using System.Linq;

namespace SistemaReservas.Server.src.Application.Services
{
    public class UsuarioService : ICreateService<Usuario>, IReadService<Usuario>, IUpdateService<Usuario>, IDeleteService<Usuario>
    {
        private readonly List<UsuarioService> _users;

        public UsuarioService()
        {
            _users = new List<UsuarioService>();
        }

        public void Create(Usuario obj)
        {
            if (obj == null)
            {
                throw new ArgumentNullException(nameof(obj), "El usuario no puede ser nulo.");
            }

            try
            {
                obj.Id = Guid.NewGuid();
                _users.Add(obj);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear el usuario: {ex.Message}");
                throw new InvalidOperationException("No se pudo crear el usuario.", ex);
            }
        }


        public Usuario GetById(Guid id)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentNullException(nameof(id), "El ID no pude ser nulo.");
            }
            return _users.FirstOrDefault(u => u.Id == id);
        }

        public List<Usuario> GetAll()
        {
            return _users;
        }

        public void Delete(Usuario obj)
        {
            if (obj == null)
            {
                throw new ArgumentNullException(nameof(obj), "El usuario no puede ser nulo.")
            }
            try
            {
                _users.Remove(obj)
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar el usuario {obj.Id}: {ex.Message}");
                throw new InvalidOperationException($"No se pudo eliminar el usuario {obj.Id}")
            }
        }
    }
}