namespace IVYPasswordGenerator.Connections;

public interface IPasswordGeneratorService
{
    string GeneratePassword(
        int length = 16,
        bool includeLowercase = true,
        bool includeUppercase = true,
        bool includeNumeric = true,
        bool includeSpecial = true);
}





