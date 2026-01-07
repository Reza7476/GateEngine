namespace GateEngine.Domain.Entities.Gates;
public class Gate
{
    public string Gate_Id { get; set; } = default!;
    public string Gate_Name { get; set; } = default!;
    public string Gate_Location { get; set; } = default!;
    public string Gate_SecretKey { get; set; } = default!;
    public string? Gate_IP { get; set; }

}
