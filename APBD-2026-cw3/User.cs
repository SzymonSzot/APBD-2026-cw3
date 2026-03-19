namespace APBD_2026_cw3;

public abstract class User
{
    private static int _identifierGenerator = 0;
    
    public int Identifier {get; set;}
    public string Name { get; set; }
    public string Surname { get; set; }
    public string Email { get; set; }
    public User(string name, string surname, string email)
        {
        Name = name;
        Surname = surname;
        Identifier = _identifierGenerator++;
        Email = email;
        }
}