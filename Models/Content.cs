namespace WebApp.Models;

public class Content
{
    [Key]
    public int ID { get; set; }
    public float Amount { get; set; } = 0 ;
    public DateTime DateOfPouring { get; set; } = DateTime.Now;
    public Silos? SilosUsed { get; set; }
    public Material? MaterialPoured { get; set; }
}