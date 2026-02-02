namespace AuthService2024328.Application.Interfaces;

public interface IPasswordHashSerivice
{
    string HashPassword (string password);
    bool VerifyPassword (string password, string hashedPassword);
}