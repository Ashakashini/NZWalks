using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NZWalks.API.CustomActionFilter;
using NZWalks.API.Models.Domain;
using NZWalks.API.Models.DTO;
using NZWalks.API.Repositories;
using System.Net;

namespace NZWalks.API.Controllers
{
    //api/Walks
    [Route("api/[controller]")]
    [ApiController]
    public class WalksController : ControllerBase
    {
        private readonly IMapper mapper;
        private readonly IWalkRepository walkRepository;

        public WalksController(IMapper mapper,IWalkRepository walkRepository)
        {
            this.mapper = mapper;
            this.walkRepository = walkRepository;
        }
        //Create new Walk
        //POST:api/Walk
        [HttpPost]
        [ValidateModel]
        public async Task<IActionResult> Create([FromBody] AddWalkRequestDto addWalkRequestDto)
        {

            
                //Map DTO to the Domain model
                var walkdomain = mapper.Map<Walk>(addWalkRequestDto);

                await walkRepository.CreateAsync(walkdomain);

                //Map Domain model to DTO

                return Ok(mapper.Map<WalkDto>(walkdomain));
           
            

        }

        //Get all Walk
        //GET:/api/Walk?filterOn=Name & filterQuery=Track&sortBy=Name &IsAscending =bool&pageNumber=1&pageSize=10
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? filterOn, [FromQuery] string? filterQuery, 
            [FromQuery] string? sortBy,[FromQuery] bool? IsAscending, 
            [FromQuery] int PageNumber = 1, [FromQuery] int PageSize=1000)
        {
           
               
                var walDomainModel = await walkRepository.GetAllAsync(filterOn, filterQuery, sortBy, IsAscending ?? true);

            //Create a exception
            //throw new Exception("This is a new exception");
                //map Domain to DTO

                return Ok(mapper.Map<List<WalkDto>>(walDomainModel));
           
        }

        //Get a Single Walk
        //GET:/api/Walk/{id}
        [HttpGet]
        [Route("{id:Guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var walksDomainmodel = await walkRepository.GetByIdAsync(id);

            if (walksDomainmodel == null)
            {
                return NotFound();
            }

            //Map Domain model to DTO
            return Ok(mapper.Map<WalkDto>(walksDomainmodel));
        }

        //Update A walk by Id
        //PUT:/api/Walk/{id}
        [HttpPut]
        [Route("{id:guid}")]
        [ValidateModel]
        public async Task<IActionResult> Update([FromRoute] Guid id,UpdateWalkRequestDto updatewalkRequest)
        {
           
                var walkDomainModel = mapper.Map<Walk>(updatewalkRequest);

                walkDomainModel = await walkRepository.UpdateAsync(id, walkDomainModel);

                if (walkDomainModel == null)
                {
                    return NotFound();
                }

                //map Domain to DTO
                return Ok(mapper.Map<WalkDto>(walkDomainModel));
           
          
        }

        //Delete a walk by Id
        //DELETE:/api/walks/{id}
        [HttpDelete]
        [Route("{id:Guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var existingDomain=await walkRepository.DeleteAsync(id);

            if(existingDomain == null)
            {
                return NotFound();
            }

            return Ok(mapper.Map<WalkDto>(existingDomain));
        }
    }
}
