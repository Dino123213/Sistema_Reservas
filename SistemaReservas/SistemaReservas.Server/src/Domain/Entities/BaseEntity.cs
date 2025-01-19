using System;
using System.Collections.Generic;
using SistemaReservas.Server.src.Domain.Events;
namespace SistemaReservas.Server.src.Domain.Entities
{
    public abstract class BaseEntity
    {
        // Propiedades
        public Guid ID { get; private set; } = Guid.NewGuid(); // ID único
        public DateTime FechaCreacion { get; private set; } = DateTime.UtcNow; // Fecha de creación
        public DateTime FechaActualizacion { get; private set; } = DateTime.UtcNow; // Fecha de última actualización
        private readonly List<DomainEvent> _eventosDominio = new(); // Lista de eventos de dominio

        // Constructor
        protected BaseEntity()
        {
            ActualizarTiempos();
        }

        public void ActualizarTiempos()
        {
            FechaActualizacion = DateTime.UtcNow;
        }

        public void AgregarEvento(DomainEvent evento)
        {
            if (evento == null)
                throw new ArgumentNullException(nameof(evento), "El evento no puede ser nulo.");

            _eventosDominio.Add(evento);
        }

        public List<DomainEvent> ObtenerEventos()
        {
            return new List<DomainEvent>(_eventosDominio);
        }

        public void LimpiarEventos()
        {
            _eventosDominio.Clear();
        }
    }
}