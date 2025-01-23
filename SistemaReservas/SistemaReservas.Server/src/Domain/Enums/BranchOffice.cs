using SistemaReservas.Server.src.Domain.ValueObjects;

namespace SistemaReservas.Server.src.Domain.Enums.BranchOffices
{
    public class BranchOffice
    {
        public String LocalName { get; set; }
        public String Adress { get; set; }
        public PhoneNumber SyteNumber { get; set; }
        public String OwnerName { get; set; }
        public PhoneNumber OwnerPhone { get; set; }

        public BranchOffice(String LN, String LA, PhoneNumber syteN, String ON, PhoneNumber ownerN)
        {
            LocalName = LN; 
            Adress = LA;
            SyteNumber = syteN;
            OwnerName = ON;
            OwnerPhone = ownerN;
        }
    }
}
