namespace PhoneBook_315.Models;

public class Person
{
    public int Id { get; set; }
    public string LastName { get; set; }
    public string FirstName { get; set; }
    
    public List<Phone> Phones { get; set; }
}

public class Phone
{
    public int Id { get; set; }
    public string Number { get; set; }
    public string Type { get; set; }
    
    public Person Person { get; set; }
    public int PersonId { get; set; }
}