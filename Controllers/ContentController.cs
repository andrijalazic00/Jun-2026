using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ContentController : ControllerBase
    {
        public readonly WebContext _webContext;

        public ContentController(WebContext context)
        {
            _webContext = context;
        }

    [HttpPost("AddContents/{SiloID}/{MaterialID}/{Amount}/{DateAdded}")]
    public async Task<ActionResult> AddContents(int SiloID, int MaterialID, float Amount, DateTime DateAdded)
    {

            var silo = await _webContext.siloses.Where( p => p.ID == SiloID).FirstOrDefaultAsync();
            if(silo == null) return BadRequest("No Silo found");

            var material = await _webContext.materials.Where( p => p.ID == MaterialID).FirstOrDefaultAsync();
            if(material == null) return BadRequest("No Material found");

           try
            {

                if(silo.Capacity >= silo.CurrentAmount + Amount)
                {                 
                        var newContent = new Content()
                        {
                        Amount = Amount,
                        DateOfPouring = DateAdded,
                        SilosUsed = silo,
                        MaterialPoured = material
                        };

                    
                    silo.CurrentAmount += Amount;

                    await _webContext.contents.AddAsync(newContent);
                    await _webContext.SaveChangesAsync();
                    return Ok($"Material {material.Name} has been added to silo {silo.Name} in contents {newContent.ID}");
                }
                else
                {
                    return BadRequest("No space in current Silo");
                }

            } 
            catch(Exception ex)
            {
                return BadRequest(ex);
            }
    }

    [HttpGet("FetchContents")]
    public async Task<ActionResult> FetchContnets()
        {
            var FetchedContents = await _webContext.contents.Include( s => s.SilosUsed).Include(m => m.MaterialPoured).Select(d => new
            {
                d.ID,
                d.Amount,
                SilosContaining = _webContext.siloses
                    .Where( d1 => d1.ID == d.SilosUsed!.ID)
                    .Select( s1 => new
                    {
                        s1.ID,
                        s1.Name,
                        s1.Capacity,
                        s1.CurrentAmount
                    })
                    .FirstOrDefault(),
                MaterialContained = _webContext.materials
                    .Where( m1 => m1.ID == d.MaterialPoured!.ID)
                    .Select( s2 => new
                    {
                        s2.ID,
                        s2.Name,
                        s2.Color
                    })
                    .FirstOrDefault()
            }).ToListAsync();
            if(FetchedContents == null) return BadRequest("List of Contents is empty");

            try
            {
                return Ok(FetchedContents);
            }
            catch(Exception ex)
            {
                return BadRequest(ex);
            }
        }
    }
}