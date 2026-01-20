using GateEngine.Domain.Entities.Categories;

namespace GateEngine.Domain.Entities.Users;
public class User
{
    public User()
    {
        UserRoles = new();
    }

    public string User_Id { get; set; } = default!;
    public string User_FirstName { get; set; } = default!;
    public string User_LastName { get; set; } = default!;
    public string? User_FatherName { get; set; }
    public string User_NationalId { get; set; } = default!;
    public string User_Mobile { get; set; } = default!;
    public string? User_HashPassword { get; set; }
    public string? User_SaltPassword { get; set; }
    public string? User_Email { get; set; }
    public string? User_MIFAREId { get; set; }
    public string? User_FaceId { get; set; }
    public string? User_QRId { get; set; }
    public string? User_MagnetismCardId { get; set; }
    public int User_LoginFailedCount { get; set; }
    public DateTime? User_LockUntil { get; set; }
    public string CategoryId { get; set; } = default!;
    public DateTime User_ValidTo { get; set; }
    public DateTime User_UpdatedAt { get; set; }
    public Category Category { get; set; } =default!;
    public List<UserRole> UserRoles { get; set; }

}
