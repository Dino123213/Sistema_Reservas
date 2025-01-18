using SistemaReservas.Server.src.Application.Interfaces.Services;
using SistemaReservas.Server.src.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SistemaReservas.Server.src.Application.Services
{
    public class UsuarioService : ICreateService<User>, IReadService<User>, IUpdateService<User>, IDeleteService<User>
    {
        private readonly List<User> _users;

        public UsuarioService()
        {
            _users = new List<User>();
        }

        public void Create(User obj)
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

        public void Update(User obj)
        {
            if (obj == null)
            {
                throw new ArgumentNullException(nameof(obj), "El usuario no puede ser nulo.");
            }
            try
            {
                var user = _users.FirstOrDefault(u => u.Id == obj.Id);
                if (user == null)
                {
                    throw new InvalidOperationException($"No se encontró el usuario {obj.Id}");
                }
                user.Name = obj.Name;
                user.Email = obj.Email;
                // TODO: Implementar el resto de propiedades
                // user.Password = obj.Password;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar el usuario {obj.Id}: {ex.Message}");
                throw new InvalidOperationException($"No se pudo actualizar el usuario {obj.Id}");
            }
        }
        public User GetById(Guid id)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentNullException(nameof(id), "El ID no pude ser nulo.");
            }
            return _users.FirstOrDefault(u => u.Id == id);
        }

        public List<User> GetAll()
        {
            return _users;
        }

        public void Delete(User obj)
        {
            if (obj == null)
            {
                throw new ArgumentNullException(nameof(obj), "El usuario no puede ser nulo.");
            }
            try
            {
                _users.Remove(obj);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar el usuario {obj.Id}: {ex.Message}");
                throw new InvalidOperationException($"No se pudo eliminar el usuario {obj.Id}");
            }
        }
    }
}