using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Nadlan.Core.DTO;
using Nadlan.Core.Services;
using ProjectNoaNadlan.Core.Models;
using ProjectNoaNadlan.Models;
using System.Collections.Generic;
namespace ProjectNoaNadlan.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssetController : ControllerBase
    {
        private readonly IAssetServices _assetServices;
        private readonly IMapper _mapper;
        public AssetController(IAssetServices assetServices,IMapper mapper)
        {
            _assetServices = assetServices;
            _mapper = mapper;
        }
        // GET: api/asset
        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var asset = await _assetServices.GetAllAsync();
            return Ok(_mapper.Map<List<AssetDTO>>(asset));
        }

        // GET api/asset/5
        [HttpGet("{id}")]
        public async Task<ActionResult> Get(int id)
        {
            var ass = await _assetServices.GetByIdAsync(id); // חפש נכס לפי מזהה
            if (ass != null)
            {
                var assets = _mapper.Map<AssetDTO>(ass);
                return Ok(assets);
            }
            return NotFound();
        }

        // POST api/asset
        [HttpPost]
        public async Task<ActionResult> Post([FromBody] AssetPostModel value)
        {
            var ass = await _assetServices.GetByIdAsync(value.Id);
            if (ass == null)
            {
                var asset = _mapper.Map<Asset>(value);
                await _assetServices.CreateAsync(asset);
                return Ok();
            }
            return Conflict();
        }

        // PUT api/asset/5
        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] AssetPostModel value)
        {
            if (id != value.Id)
            {
                return BadRequest("Id mismatch between URL and body");
            }
            var existingAsset = await _assetServices.GetByIdAsync(id);
            if (existingAsset == null)
            {
                return NotFound($"Asset with ID {id} not found.");
            }
            var updatedAsset = _mapper.Map<Asset>(value);
           await _assetServices.UpdateAsync(id, updatedAsset);
            return Ok(updatedAsset);
        }

        // DELETE api/asset/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            Asset ass = await _assetServices.GetByIdAsync(id);
            if (ass != null)
            {
                await _assetServices.DeleteAsync(id);
                return Ok(ass);
            }
            return BadRequest();
        }
    }
}

