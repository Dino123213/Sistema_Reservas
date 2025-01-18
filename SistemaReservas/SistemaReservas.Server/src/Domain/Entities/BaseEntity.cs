namespace SistemaReservas.Server.src
{
    using System;

    namespace Dominio
    {
        public abstract class BaseEntity
        {
            // Propiedades
            public Guid ID { get; private set; } = Guid.NewGuid(); // ID único
            public DateTime FechaCreacion { get; private set; } = DateTime.UtcNow; // Fecha de creación
            public DateTime FechaActualizacion { get; private set; } = DateTime.UtcNow; // Fecha de última actualización

            // Constructor
            protected BaseEntity()
            {
                ActualizarTiempos();
            }

            // Método para actualizar tiempos
            public void ActualizarTiempos()
            {
                FechaActualizacion = DateTime.UtcNow;
            }
        }
    }
}
