using SistemaReservas.Server.src.Application.Services;
using SistemaReservas.Server.src.Dominio;
using SistemaReservas.Server.src.Domain.Entities;
namespace SistemaReservas.Server.src.Domain.ValueObjects
{
    public class Team : BaseEntity
    {
        public String Tipo { get; set; } //Mixto
        public int Size { get; set; }
        public Team(User user, String tipo, int size) { 
            Tipo = tipo;
            Size = size;
            System.Console.WriteLine("El usuario"+ " "+ user.Name+ "Se hace cargo de su equipo el cual es de "+ Size +" Jugadores y es "+ Tipo);
        }
    }
}
