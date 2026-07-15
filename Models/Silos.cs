namespace WebApp.Models;

public class Silos
{
    [Key]
    public int ID { get; set; }
    public required string Name { get; set; }
    public float Capacity { get; set; } = 0;
    public float CurrentAmount { get; set; } = 0;
    public List<Content>? Contents { get; set; } = [];
}