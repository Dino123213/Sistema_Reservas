using SistemaReservas.Server.src.Application.Services;
using SistemaReservas.Server.src.Domain.Enums;
using SistemaReservas.Server.src.Domain.Entities;
namespace SistemaReservas.Server.src.Domain.ValueObjects
{
    public class PTeam : BaseEntity
    {
        public Sexo Tipo { get; set; } //Mixto, Masculino, Femenino
        public int Size { get; set; }//Limite de personas total en la reserva
        public List<User> team;
        public User Lider { get; set; }
        public Boolean SearchingRival { get; set; }
        public PTeam (User user, Sexo tipo, int size) {  //Constructor para equipos con miembros ocultos
            Lider = user;
            Lider = user;
            Tipo = tipo;
            Size = size;
            System.Console.WriteLine("El usuario" + " " + user.Name + "Se hace cargo de su equipo el cual es de " + Size + " Jugadores y es " + Tipo);
            SearchingRival = true;
        }

        public PTeam (User user, List<User> Team, Sexo tipo, int size) //Constructor para equipos con miembros visibles
        {
            Lider = user;
            Tipo = tipo;
            Size = size;
            team = Team;
            SearchingRival = true;
        }

        public PTeam (User user, List<User> Team, int size)
        {
            Lider = user;
            team = Team; // Puede ser nulo
            Size=size;
            SearchingRival = false;//Team sera un solo team en el cual se encargaran los jugadores
        }

        public void BreakTeam()
        {
            //En caso de que la reserva expire o se cancele la reserva
            team.Clear();
            Lider = null;
        }
    }
}
