using SistemaReservas.Server.src.Domain.Interfaces;
namespace SistemaReservas.Server.src.Application.Services.Validation
{
    public class ValidationService<T> where T : class
    {
        private readonly IValidator<T> _validator;

        public ValidationService(IValidator<T> validator)
        {
            _validator = validator ?? throw new ArgumentNullException(nameof(validator));
        }

        public bool Validate(T entity)
        {
            if (entity == null)
            {
                throw new ArgumentNullException(nameof(entity));
            }
            return _validator.Validate(entity);
        }
    }
}
