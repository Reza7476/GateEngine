using GateEngine.Domain.Entities.Users.Exceptions;

namespace GateEngine.Domain.Entities.Users.Extensions;
public static class NationalIdExtension
{
    public static void ValidNationalId(this string nationalId)
    {
        if (string.IsNullOrWhiteSpace(nationalId))
            throw new InvalidNationalIdException("NationalIdCanNotBeNull");

        if (nationalId.Length != 10 || !nationalId.All(char.IsDigit))
            throw new InvalidNationalIdException("InvalidNationalId");

        var digits = nationalId.Select(c => c - '0').ToArray();
        var sum = 0;
        for (int i = 0; i < 9; i++)
            sum += digits[i] * (10 - i);

        var remainder = sum % 11;
        var control = digits[9];

        var isValid = remainder < 2 ? control == remainder :
            control == 11 - remainder;

        if (!isValid)
            throw new InvalidNationalIdException("InvalidNationalId");

    }
}
