using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Nadlan.Core.DTO;
using Nadlan.Core.Services;
using ProjectNoaNadlan.Core.Models;
using ProjectNoaNadlan.Models;
using System.Collections.Generic;

namespace ProjectNoaNadlan.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PropertyOwnerController : ControllerBase
    {
        private readonly IPropertyOwnerServices _propertyOwnerServices;
        private readonly IMapper _mapper;
        public PropertyOwnerController(IPropertyOwnerServices propertyOwnerServices, IMapper mapper)
        {
            _propertyOwnerServices = propertyOwnerServices;
            _mapper = mapper;
        }


        // GET: api/propertyowner
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var pro=await _propertyOwnerServices.GetAllAsync();
            return Ok(_mapper.Map<List<PropertyOwnerDTO>>(pro));
        }


        // GET api/propertyowner/5
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var pro =await _propertyOwnerServices.GetByIdAsync(id);
            if (pro != null)
            {
                var property=_mapper.Map<PropertyOwnerDTO>(pro);
                return Ok(property);
            }
            return NotFound();
        }

        // POST api/propertyowner
        [HttpPost]
        public async Task<ActionResult> Post([FromBody] PropertyOwnerPostModel value)
        {
            var b =await _propertyOwnerServices.GetByIdAsync(value.Id);
            if (b == null)
            {
                var pro=_mapper.Map<PropertyOwner>(value);
                await _propertyOwnerServices.CreateAsync(pro);
                return Ok();
            }
            return Conflict();
        }

        // PUT api/propertyowner/5
        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] PropertyOwnerPostModel value)
        {
            if (id != value.Id)
            {
                return BadRequest("ID mismatch between URL and body.");
            }
            var existingOwner =await _propertyOwnerServices.GetByIdAsync(id);
            if (existingOwner == null)
            {
                return NotFound($"Property Owner with ID {id} not found.");
            }
            var ownerToUpdate = _mapper.Map<PropertyOwner>(value);
            await _propertyOwnerServices.UpdateAsync(id, ownerToUpdate);
            return Ok(ownerToUpdate);
        }

        // DELETE api/propertyowner/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            PropertyOwner ass =await _propertyOwnerServices.GetByIdAsync(id);
            if (ass != null)
            {
                await _propertyOwnerServices.DeleteAsync(id);
                return Ok(ass);
            }
            return BadRequest();
        }
    }
}
