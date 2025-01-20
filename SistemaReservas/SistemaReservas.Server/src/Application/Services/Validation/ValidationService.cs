using SistemaReservas.Server.src.Domain.Interfaces;

namespace SistemaReservas.Server.src.Application.Services.Validation
{
    public class ValidationService<T> where T : class
    {
        private readonly IValidator<T> _validator;

        public ValidationService(IValidator<T> validator)
        {
            _validator = validator;
        }
        public virtual bool Validate(T entity)
        {
            return _validator.Validate(entity);
        }
    }
}
