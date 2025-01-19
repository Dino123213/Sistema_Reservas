using SistemaReservas.Server.src.Domain.Interfaces;

namespace SistemaReservas.Server.src.Application.Validation
{
    public class ValidationManager
    {
        public readonly Dictionary<Type, object> _validators = new();

        public void RegisterValidator<T>(IValidator<T> validator) where T : class
        {
            _validators[typeof(T)] = validator;
        }

        public bool Validate<T>(T entity) where T : class
        {
            if (_validators.TryGetValue(typeof(T), out object? validator))
            {
                return ((IValidator<T>)validator).Validate(entity);
            }
            throw new InvalidOperationException($"No hay un validador registrado para el tipo {typeof(T).Name}.");
        }

    }
}
