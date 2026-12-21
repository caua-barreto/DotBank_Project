namespace Banco.Interface.Enums;

public enum LoanStatus
{
    Inactive = 0, // False: sem dívida

    Active = 1,   // True: com dívida em aberto

    Blocked = 2   // Bloqueado
}
