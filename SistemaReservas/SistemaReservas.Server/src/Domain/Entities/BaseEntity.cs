using System;
using System.Collections.Generic;
using SistemaReservas.Server.src.Application.Helpers;
using SistemaReservas.Server.src.Domain.Events;
namespace SistemaReservas.Server.src.Domain.Entities
{
    public abstract class BaseEntity
    {
        // Propiedades
        public Guid Id { get; protected set; } = Guid.NewGuid(); // ID único
        public DateTime CreatedAt { get; protected set; } = DateTime.UtcNow; // Fecha de creación
        public DateTime UpdatedAt { get; protected set; } = DateTime.UtcNow; // Fecha de última actualización
        private readonly List<DomainEvent> _domainEvents = new(); // Lista de eventos de dominio

        // Constructor
        protected BaseEntity() { }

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