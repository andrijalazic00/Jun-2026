namespace WebApp.Models;

    public class WebContext:DbContext
    {
        //public WebContext(DbContextOptions<WebContext> options):base(options)
        public DbSet<Silos> siloses { get; set; }
        public DbSet<Material> materials { get; set; }
        public DbSet<Content> contents { get; set; }

        public WebContext(DbContextOptions<WebContext> options) : base(options)
        {
            
        }
    }
