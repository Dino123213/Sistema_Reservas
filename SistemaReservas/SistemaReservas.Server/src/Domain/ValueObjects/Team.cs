using SistemaReservas.Server.src.Application.Services;
using SistemaReservas.Server.src.Domain.Enums;
using SistemaReservas.Server.src.Domain.Entities;
namespace SistemaReservas.Server.src.Domain.ValueObjects
{
    public class Team : BaseEntity
    {
        public Sexo Tipo { get; set; } //Mixto
        public int Size { get; set; }
        public List<User> team;
        public Team(User user, Sexo tipo, int size) { 
            Tipo = tipo;
            Size = size;
            System.Console.WriteLine("El usuario"+ " "+ user.Name+ "Se hace cargo de su equipo el cual es de "+ Size +" Jugadores y es "+ Tipo);
        }

        public Team(User user, List<User> Team, Sexo tipo, int size)
        {
            Tipo = tipo;
            Size = size;
            team = Team;
        }
    }
}
