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
    public class BrokerController : ControllerBase
    {
        private readonly IBrokerServices _brokerServices;
        private readonly IMApper _mapper;
        public BrokerController(IBrokerServices brokerServices, IMApper mapper)
        {
            _brokerServices = brokerServices;
            _mapper = mapper;
        }

        // GET: api/broker
        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var brok = await _brokerServices.GetAllAsync();
            return Ok(_mapper.Map<List<BrokerDTO>>(brok));
        }

        // GET api/broker/5
        [HttpGet("{id}")]
        public async Task<ActionResult> Get(int id)
        {
            var bro=await _brokerServices.GetByIdAsync(id);
            if (bro != null)
            {
                var broker = _mapper.Map<BrokerDTO>(bro);
                return Ok(broker);
            }
            return NotFound();
        }

        // POST api/broker
        [HttpPost]
        public async Task<ActionResult> Post([FromBody] BrokerPostModel value)
        {
            var bro=await _brokerServices.GetByIdAsync(value.Id);
            if (bro == null)
            {
                var broker=_mapper.Map<Broker>(value);
                _brokerServices.Create(broker);
                return Ok();
            }
            return Conflict();
        }

        // PUT api/broker/5
        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] BrokerPostModel value)
        {
            if (id != value.Id)
            {
                return BadRequest("ID mismatch between URL and body.");
            }
            var existingBroker =await _brokerServices.GetByIdAsync(id);
            if (existingBroker == null)
            {
                return NotFound($"Broker with ID {id} not found.");
            }
            var brokerToUpdate = _mapper.Map<Broker>(value);
            _brokerServices.UpdateAsync(id, brokerToUpdate);
            return Ok(brokerToUpdate);
        }

        // DELETE api/broker/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            Broker ass =await _brokerServices.GetByIdAsync(id);
            if (ass != null)
            {
                await _brokerServices.DeleteAsync(id);
                return Ok(ass);
            }
            return BadRequest();
        }
    }
}
