using Microsoft.AspNetCore.Mvc;
using WebApp.DTO;

namespace WebApp.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MaterialController : ControllerBase
    {
        public readonly WebContext _webContext;

        public MaterialController(WebContext context)
        {
            _webContext = context;
        }

    [HttpPost("AddMaterial")]
    public async Task<ActionResult> AddMaterial([FromBody] MaterialDTO materialDTO)
    {

            if(materialDTO == null) return BadRequest(" No information about material has been added");

            try
            {

                var material = new Material
                {
                    Name = materialDTO.Name,
                    Color = materialDTO.Color,
                };
                await _webContext.materials.AddAsync(material);
                await _webContext.SaveChangesAsync();
                return Ok(material);
            }
            catch(Exception ex)
            {
                return BadRequest(ex);
            }
    }

        [HttpGet("FetchMaterials")]
    public async Task<ActionResult> FetchMaterials()
        {
            var FetchedMaterials = await _webContext.materials.ToListAsync();
            if(FetchedMaterials == null) return BadRequest(" No materials found");

            try
            {
                return Ok(FetchedMaterials);
            }
            catch(Exception ex)
            {
                return BadRequest(ex);
            }
        }
    }
}