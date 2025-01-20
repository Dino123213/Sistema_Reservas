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
        public List<User> confirmed;
        public List<User> pending;
        public User Lider { get; set; }

        public bool teamConfirmed=false;
        
        public PTeam(String name, User user, int size) //Constructor para equipos con miembros ocultos
        {                                              
            TeamName = name;
            Lider = user;
            Lider = user;
            Size = size;
            System.Console.WriteLine("El usuario" + " " + user.Name + "Se hace cargo de su equipo el cual es de " + Size + " Jugadores y es " + Tipo);
            
        }

        public PTeam(String name, User user, List<User> Team, int size) //Constructor para equipos con miembros visibles
        {
            TeamName = name;
            Lider = user;
            Size = size;
            pending = Team;
        
        }

        public void BreakTeam()
        {
            //En caso de que la reserva expire o se cancele la reserva
            confirmed.Clear();
            pending.Clear();
            Lider = null;
        }
        public Boolean addMember(User user)
        {
            Boolean result = pending.Count + confirmed.Count < Size;
            if (result)
            {
                pending.Add(user);
            }
            return result;
        }
        public void ConfirmMember(User user)
        {
            if (pending.Remove(user))
            {
                confirmed.Add(user);
            }
            teamConfirmed=true;
        }
        public Boolean RemoveMember(User user)
        {
            Boolean result = pending.Remove(user) || confirmed.Remove(user);
            if (result)
            {
                System.Console.WriteLine("El usuario fue removido con exito");
            }
            else
            {
                System.Console.WriteLine("El usuario no se encuentra en el equipo");
            }
            return result;
        }
        public void CambiarLider(User user)
        {
            if (user != null)
            {
                Lider= user;
                System.Console.WriteLine("Lider cambiado con exito");
            }
        }

        public Boolean isFull()
        {
            return pending.Count+confirmed.Count==Size;
        }

    }
}
