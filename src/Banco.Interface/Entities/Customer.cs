using System.Net.Mail; // é daqui que vem o MailAddress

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
private Customer() {} // o EF-CORE usa esse construtor para montar o objeto ao ler do Postgres


// Declarando o construtor ( o ID será gerado no DataBase )
// Cada linha verifica um dado e só guarda se ele estiver correto
public Customer(string firstName, string lastName, Gender gender,
                string email, string cpf, string cellNumber, DateOnly birthDate)
{
    FirstName  = CheckName(firstName, 50);
    LastName   = CheckName(lastName, 100);
    Gender     = CheckGender(gender);
    Email      = CheckEmail(email);
    Cpf        = CheckCpf(cpf);
    CellNumber = CheckCellNumber(cellNumber);
    BirthDate  = CheckBirthDate(birthDate);
    CreatedDate = DateTime.UtcNow;
}

//=============================================================//
// Métodos que modificam o cliente (usam as mesmas verificações)

public void CellnumChange(string cellNumber)
{
    var newNumber = CheckCellNumber(cellNumber);
    Console.WriteLine($"Numero de celular da conta {Id} sofreu modificacao! --> {CellNumber} para {newNumber} ");
    CellNumber = newNumber;
}


public void EmailChange(string email)
{
    var newEmail = CheckEmail(email);
    Console.WriteLine($"Email da conta {Id} sofreu modificacao! --> {Email} para {newEmail} ");
    Email = newEmail;
}

//=============================================================//
// Verificações: cada uma devolve o valor corrigido ou lança um erro


// NOME: não pode ser vazio nem passar do tamanho da coluna no banco
private static string CheckName(string name, int maxLength)
{
    if (string.IsNullOrWhiteSpace(name))
        throw new ArgumentException("Nome e sobrenome são obrigatórios.");

    name = name.Trim(); // tira espaços do começo e do fim

    if (name.Length > maxLength)
        throw new ArgumentException($"O nome passou de {maxLength} caracteres.");

    return name;
}


// GÊNERO: precisa ser um dos valores do enum
private static Gender CheckGender(Gender gender)
{
    if (!Enum.IsDefined(gender))
        throw new ArgumentException("Gênero inválido.");

    return gender;
}


// E-MAIL: precisa ter formato de e-mail; é guardado em minúsculas
private static string CheckEmail(string email)
{
    if (string.IsNullOrWhiteSpace(email))
        throw new ArgumentException("O e-mail é obrigatório.");

    email = email.Trim().ToLowerInvariant();

    // MailAddress é a classe do .NET que sabe ler um e-mail
    bool validFormat = MailAddress.TryCreate(email, out var address) && address.Address == email;

    if (!validFormat || email.Length > 200)
        throw new ArgumentException("E-mail inválido.");

    return email;
}


// CELULAR: guarda só os números, 10 ou 11 dígitos (com DDD)
private static string CheckCellNumber(string cellNumber)
{
    var digits = OnlyDigits(cellNumber);

    if (digits.Length < 10 || digits.Length > 11)
        throw new ArgumentException("O celular deve ter 10 ou 11 dígitos, com DDD.");

    return digits;
}


// NASCIMENTO: o cliente precisa ter 18 anos ou mais
private static DateOnly CheckBirthDate(DateOnly birthDate)
{
    var today = DateOnly.FromDateTime(DateTime.UtcNow);
    var latestAllowed = today.AddYears(-18); // quem nasceu depois disso é menor

    if (birthDate > latestAllowed)
        throw new ArgumentException("O cliente deve ter pelo menos 18 anos.");

    return birthDate;
}


// CPF: guarda só os números e confere se é um CPF válido
private static string CheckCpf(string cpf)
{
    var digits = OnlyDigits(cpf);

    if (!ValidCpf(digits))
        throw new ArgumentException("CPF inválido.");

    return digits;
}


// Regra oficial do CPF
private static bool ValidCpf(string cpf)
{
    // Verificação 1: precisa ter 11 dígitos
    if (cpf.Length != 11)
        return false;

    // Verificação 2: não pode ser tudo igual (111.111.111-11)
    if (cpf.Distinct().Count() == 1)
        return false;

    // Verificação 3: os 2 últimos números (dígitos verificadores) são calculados a partir dos outros
    int DV1 = cpf[9] - '0';   // - '0' transforma o caractere '7' no número 7
    int DV2 = cpf[10] - '0';

    return DV1 == CalculateDigit(cpf, 9) && DV2 == CalculateDigit(cpf, 10);
}


// Calcula um dígito verificador usando os primeiros "quantity" números do CPF
private static int CalculateDigit(string cpf, int quantity)
{
    int sum = 0;
    int weight = quantity + 1; // o peso começa em 10 (ou 11) e vai descendo até 2

    for (int i = 0; i < quantity; i++)
    {
        sum += (cpf[i] - '0') * weight;
        weight--;
    }

    int rest = sum % 11;

    return rest < 2 ? 0 : 11 - rest;
}


// tira pontos, traços, parênteses e espaços
private static string OnlyDigits(string value) =>
    new((value ?? string.Empty).Where(char.IsDigit).ToArray());

}
