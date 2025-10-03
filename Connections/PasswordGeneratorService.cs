using PasswordGenerator;

namespace IVYPasswordGenerator.Connections;

public class PasswordGeneratorService : IPasswordGeneratorService
{
    public string GeneratePassword(
        int length = 16,
        bool includeLowercase = true,
        bool includeUppercase = true,
        bool includeNumeric = true,
        bool includeSpecial = true)
    {
        if (length < 8 || length > 128)
        {
            throw new ArgumentOutOfRangeException(nameof(length), "Password length must be between 8 and 128.");
        }

        IPassword generator = new Password(length);

        var optionAppliers = new (bool enabled, Func<IPassword, IPassword> apply)[]
        {
            (includeLowercase, p => p.IncludeLowercase()),
            (includeUppercase, p => p.IncludeUppercase()),
            (includeNumeric,    p => p.IncludeNumeric()),
            (includeSpecial,    p => p.IncludeSpecial()),
        };

        foreach (var (enabled, apply) in optionAppliers)
        {
            if (enabled)
            {
                generator = apply(generator);
            }
        }

        return generator.Next();
    }
}



