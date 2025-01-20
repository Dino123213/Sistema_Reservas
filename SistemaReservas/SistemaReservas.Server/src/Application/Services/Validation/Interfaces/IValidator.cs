namespace SistemaReservas.Server.src.Application.Services.Validation.Interfaces
{
    public interface IValidator<T>
    {
        bool Validate(T entity);
    }
}
