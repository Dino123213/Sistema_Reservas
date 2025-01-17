namespace SistemaReservas.Server.src.Application.Interfaces.Services
{
    public interface ICreateService<T>
    {
        void Create(T obj);
    }
}