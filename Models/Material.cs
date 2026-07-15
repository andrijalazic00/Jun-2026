namespace WebApp.Models;

public class Material
{
    [Key]
    public int ID { get; set; }
    public required string Name { get; set; }
    public required string Color { get; set; }
    public List<Content>? Contents { get; set; } = [];
}