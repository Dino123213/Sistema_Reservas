using System;
using System.Collections.Generic;
using SistemaReservas.Server.src.Application.Helpers;
using SistemaReservas.Server.src.Domain.Events;
namespace SistemaReservas.Server.src.Domain.Entities
{
    public abstract class BaseEntity
    {
        // Propiedades
        public Guid Id { get; protected set; } // ID único
        public DateTime CreatedAt { get; protected set; } // Fecha de creación
        public DateTime UpdatedAt { get; protected set; } // Fecha de última actualización
        private readonly List<DomainEvent> _domainEvents;  // Lista de eventos de dominio

        // Constructor
        protected BaseEntity()
        {
            this.Id = Guid.NewGuid();
            this.CreatedAt = DateTime.UtcNow;
            this.UpdatedAt = DateTime.UtcNow;
            this._domainEvents = new List<DomainEvent>();
        }

        public void UpdateUpdatedAt()
        {
            UpdatedAt = DateTime.UtcNow;
        }

        public void AddDomainEvent(DomainEvent evento)
        {
            Validator.NotNullObject(evento, "evento");
            _domainEvents.Add(evento);
        }

        public IReadOnlyList<DomainEvent> GetEvents()
        {
            return _domainEvents.AsReadOnly();
        }

        public void ClearEvents()
        {
            _domainEvents.Clear();
        }
    }
}