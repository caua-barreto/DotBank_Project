namespace Banco.Interface.Entities;

public enum Gender
{

    Outros = 0,

    Male = 1,

    Female = 2
    
}
public class Customer
{
    // Declarando os atributos da classe

    //=============================================================//

    // Um cliente pode ter mais de uma conta, o ID será agregador
    public int Id {get; private set;} 

    public string FirstName {get; private set;} = string.Empty;

    public string LastName {get; private set;} = string.Empty;

    public Gender Gender {get; private set;}

    public string Email {get; private set;} = string.Empty;

    public string Cpf {get; private set;} = string.Empty;

    public string CellNumber {get; private set;} = string.Empty;

    public DateOnly BirthDate {get; private set;} // Dateonly não tem horário

    public DateTime CreatedDate {get; private set;}

//=============================================================//

// EF Core nesse momento
private Customer() {} // EF-CORE irá criar essa table no Postegree


// Declarando o construtor ( o ID será gerado no DataBase )
public Customer(string firstName, string lastName, Gender gender,
                string email, string cpf, string cellNumber, DateOnly birthDate)
{
    FirstName = firstName;
    LastName = lastName;
    Gender = gender;
    Email = email;
    Cpf = cpf;
    CellNumber = cellNumber;
    BirthDate = birthDate;
    CreatedDate = DateTime.UtcNow;
}


public void CellnumChange(string cellNumber)
{
    Console.WriteLine($"Numero de celular da conta {Id} sofreu modificacao! --> {CellNumber} para {cellNumber} ");
    CellNumber = cellNumber;
}

}