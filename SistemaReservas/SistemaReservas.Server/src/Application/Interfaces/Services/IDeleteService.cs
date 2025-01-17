using System;
using System.Collections.Generic;

namespace SistemaReservas.Server.src.Application.Interfaces.Services
{
    public interface IDeleteService<T>
    {
        void Delete(T obj);
    }
}