using SistemaReservas.Server.src.Domain.ValueObjects;

namespace SistemaReservas.Server.src.Domain.Enums
{
    public class BranchOffice
    {
        public string LocalName { get; set; }
        public string Adress { get; set; }
        public PhoneNumber SyteNumber { get; set; }
        public string OwnerName { get; set; }
        public PhoneNumber OwnerPhone { get; set; }

        public BranchOffice(string LN, string LA, PhoneNumber syteN, string ON, PhoneNumber ownerN)
        {
            LocalName = LN;
            Adress = LA;
            SyteNumber = syteN;
            OwnerName = ON;
            OwnerPhone = ownerN;
        }
    }
}
