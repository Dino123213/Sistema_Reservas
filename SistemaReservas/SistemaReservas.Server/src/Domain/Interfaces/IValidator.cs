namespace SistemaReservas.Server.src.Domain.Interfaces
{
    public interface IValidator<T> where T : class
    {
        bool Validate(T entity);
    }
}
