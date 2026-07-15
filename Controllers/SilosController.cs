using Microsoft.AspNetCore.Mvc;
using WebApp.DTO;

namespace WebApp.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SilosController : ControllerBase
    {
        public readonly WebContext _webContext;

        public SilosController(WebContext context)
        {
            _webContext = context;
        }

    [HttpPost("AddSilo")]
    public async Task<ActionResult> AddSilo([FromBody] SilosDTO silosDTO)
    {

            if(silosDTO == null) return BadRequest(" No information about Silo has been added");

            try
            {

                var silo = new Silos
                {
                    Name = silosDTO.Name,
                    Capacity = silosDTO.Capacity,
                };
                await _webContext.siloses.AddAsync(silo);
                await _webContext.SaveChangesAsync();
                return Ok(silo);
            }
            catch(Exception ex)
            {
                return BadRequest(ex);
            }
    }

    [HttpGet("FetchSiloses")]
    public async Task<ActionResult> FetchSiloses()
        {
            var FetchedSilos = await _webContext.siloses.ToListAsync();
            if(FetchedSilos == null) return BadRequest("List of Siloses in Database is empty");
            try
            {
                return Ok(FetchedSilos);
            }
            catch(Exception ex)
            {
                return BadRequest(ex);
            }
        }

    [HttpGet("FetchContentsInSilo/{SiloID}")]
    public async Task<ActionResult> FetchContentsInSilo(int SiloID)
        {
            var contentsInSilo = await _webContext.contents
            .Where( c => c.SilosUsed!.ID == SiloID)
            .Select( s => new
            {
                s.ID,
                s.Amount,
                s.DateOfPouring,
                s.MaterialPoured
            }).ToListAsync();

            if(contentsInSilo == null) return BadRequest("No Silo Found or is Empty");
            try
            {
                return Ok(contentsInSilo);
            }
            catch(Exception ex)
            {
                return BadRequest(ex);
            }
        }
    }
}