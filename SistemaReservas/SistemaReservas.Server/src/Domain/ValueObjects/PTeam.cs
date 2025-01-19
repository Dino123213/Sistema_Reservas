using SistemaReservas.Server.src.Application.Services;
using SistemaReservas.Server.src.Domain.Enums;
using SistemaReservas.Server.src.Domain.Entities;
using System.Xml.Linq;
namespace SistemaReservas.Server.src.Domain.ValueObjects
{
    public class PTeam : BaseEntity
    {
        public String TeamName;
        public Sexo Tipo { get; set; } //Mixto, Masculino, Femenino
        public int Size { get; set; }//Limite de personas total en la reserva
        public List<User> team;
        public User Lider { get; set; }
        public Boolean SearchingRival { get; set; }
        public PTeam(String name, User user, Sexo tipo, int size)
        {  //Constructor para equipos con miembros ocultos
            TeamName = name;
            Lider = user;
            Lider = user;
            Tipo = tipo;
            Size = size;
            System.Console.WriteLine("El usuario" + " " + user.Name + "Se hace cargo de su equipo el cual es de " + Size + " Jugadores y es " + Tipo);
            SearchingRival = true;
        }

        public PTeam(String name, User user, List<User> Team, Sexo tipo, int size) //Constructor para equipos con miembros visibles
        {
            TeamName = name;
            Lider = user;
            Tipo = tipo;
            Size = size;
            team = Team;
            SearchingRival = true;
        }

        public PTeam(User user, List<User> Team, int size)
        {
            TeamName = "";
            Lider = user;
            team = Team; // Puede ser nulo
            Size = size;
            SearchingRival = false;//Team sera un solo team en el cual se encargaran los jugadores
        }

        public void BreakTeam()
        {
            //En caso de que la reserva expire o se cancele la reserva
            team.Clear();
            Lider = null;
        }

        public void AddMember(User user)
        {
            if (SearchingRival && team.Count < Size / 2)
            {
                team.Add(user);
            }
            else
            {
                System.Console.WriteLine("El equipo esta lleno");
            }


        }
        public void RemoverMiembro(User user)
        {
            if (team.Remove(user))
            {
                System.Console.WriteLine("El usuario fue removido con exito");
            }
            else
            {
                System.Console.WriteLine("El usuario no se encuentra en el equipo");
            }
        }
        public void CambiarLider(User user)
        {
            if (user != null)
            {
                Lider= user;
                System.Console.WriteLine("Lider cambiado con exito");
            }
        }

    }
}
