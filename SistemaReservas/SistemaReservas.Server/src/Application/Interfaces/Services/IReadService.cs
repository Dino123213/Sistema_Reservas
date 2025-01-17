using System;
using System.Collections.Generic;

namespace SistemaReservas.Server.src.Application.Interfaces.Services
{
    public interface IReadService<T>
    {
        T GetById(Guid id);
        List<T> GetAll();
    }
}