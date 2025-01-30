using SistemaReservas.Server.src.Application.Services;
using SistemaReservas.Server.src.Domain.Enums;
using SistemaReservas.Server.src.Domain.Entities;
using System.Xml.Linq;
using System.Runtime.CompilerServices;

namespace SistemaReservas.Server.src.Domain.ValueObjects
{
    public class PTeam : BaseEntity
    {
        public String TeamName;
        public TSex Type { get; set; } //Masculino, Femenino
        public Sexo Isex {  get; set; }//Masculino, Femenino, Mixto
        public int Size { get; set; }//Limite de personas total en la reserva
        public List<User> confirmed;
        public List<User> pending;
        public List<User> all;
        public User Lider { get; set; }

        public bool teamConfirmed=false;
        
        public PTeam(String name, User user, int size, TSex type) //Constructor para equipos con miembros ocultos
        {                                              
            TeamName = name;
            Lider = user;
            Lider = user;
            Size = size;
            Type = type;
            confirmed = new List<User>();
            pending = new List<User>();
            all = new List<User>();
            confirmed.Add(user);
            all.Add(user);
            System.Console.WriteLine("El usuario" + " " + user.Name + "Se hace cargo de su equipo el cual es de " + Size + " Jugadores y es " + Type);
            
        }

        public PTeam(String name, User user, int size) //Constructor para partidos privados
        {
            TeamName = name;
            Lider = user;
            Lider = user;
            Size = size;
            confirmed = new List<User>();
            pending = new List<User>();
            all = new List<User>();
            confirmed.Add(user);
            all.Add(user);
            System.Console.WriteLine("El usuario" + " " + user.Name + "Se hace cargo de su equipo el cual es de " + Size + " Jugadores y es " + Type);

        }

        public PTeam(String name, User user, List<User> Team, int size) //Constructor para equipos con miembros visibles
        {
            TeamName = name;
            Lider = user;
            Size = size;
            pending = Team;
            Isex = user.Sex;

            if (user.Sex == Sexo.Femenino){
                Type=TSex.Femenino;
            }
            else
            {
                Type = TSex.Masculino;
                Isex = Sexo.Masculino;
            }
            for (int i = 0; i < Team.Count; i++)
            {
                User current = Team[i];

                // Si el sexo del actual difiere del siguiente, salimos del bucle
                if (Isex != current.Sex)
                {
                    Type = TSex.Mixto;
                    return;
                }

                Console.WriteLine(current.Name);
            }

        }

        public TSex getGender()
        {
            return Type;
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
            if(user.Sex != Isex)
            {
                Type = TSex.Mixto;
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
