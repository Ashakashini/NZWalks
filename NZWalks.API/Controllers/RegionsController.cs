using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using NZWalks.API.CustomActionFilter;
using NZWalks.API.Data;
using NZWalks.API.Models.Domain;
using NZWalks.API.Models.DTO;
using NZWalks.API.Repositories;
using System.Text.Json;

namespace NZWalks.API.Controllers
{
    //https://localhost:7111/api/Region
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize]
    public class RegionsController : ControllerBase
    {
        private readonly NZWalksDbContext dbContext;
        private readonly IRegionRepository regionRepository;
        private readonly IMapper mapper;
        private readonly ILogger<RegionsController> logger;

        public RegionsController(NZWalksDbContext dbContext,IRegionRepository regionRepository,IMapper mapper,ILogger<RegionsController> logger)
        {
            this.dbContext = dbContext;
            this.regionRepository = regionRepository;
            this.mapper = mapper;
            this.logger = logger;
        }
        //GET ALL REGIONS
        //GET:https://localhost:7111/api/Region
        [HttpGet]
        //[Authorize(Roles = "Reader")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                //throw new Exception("This is a custom exception");
                //logger.LogInformation("GetAllRegions Action Method was invoked");
                //logger.LogWarning("This is a warning log");
                //logger.LogError("This is a error log");
                //Get Region Domain model from the Database
                var regionsDomain = await regionRepository.GetAllAsync();

                //Map region Domain Model to Region DTO
                //var regionDto = new List<RegionsDto>();
                //foreach (var regionDomain in regionsDomain)
                //{
                //    regionDto.Add(new RegionsDto()
                //    {
                //        Id = regionDomain.Id,
                //        Name = regionDomain.Name,
                //        Code = regionDomain.Code,
                //        RegionImageUrl = regionDomain.RegionImageUrl
                //    });


                //}

                //Map Domain Model to DTO
                //var regionDto = mapper.Map<List<Region>>(regionsDomain);



                //Return DTOs
                logger.LogInformation($"Finished GetAllRegions request with data:{JsonSerializer.Serialize(regionsDomain)}");
                return Ok(mapper.Map<List<Region>>(regionsDomain));
            }
            catch (Exception ex)
            {
                logger.LogError(ex,ex.Message);
                throw;
            }

           
        }

        //GET Single Region(Get by id)
        //GET:https://localhost:7111/api/Region/{id}
        [HttpGet("{id:guid}")]
        //[Authorize(Roles = "Reader")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            //Get Region Domain Model from the database
            var regionDomain=await regionRepository.GetByIdAsync(id);
            //(or)
            //var regionDomain = dbContext.Regions.FirstOrDefault(x => x.Id == id);
            if (regionDomain == null)
            {
                return NotFound();
            }
            //Map Region Domain To the Region DTO
            //var regionDto = new RegionsDto
            //{
            //    Id = regionDomain.Id,
            //    Name = regionDomain.Name,
            //    Code = regionDomain.Code,
            //    RegionImageUrl = regionDomain.RegionImageUrl
            //};

            //Return DTOs to the client
            return Ok(mapper.Map<RegionsDto>(regionDomain));
        }

        //POST create a new Region
        //POST://https://localhost:7111/api/Regions
        [HttpPost]
        [ValidateModel]
        //[Authorize(Roles = "Writer")]
        public async Task<IActionResult> Create([FromBody] AddRegionRequestDto regionrequestDto)
        {
            //Map or convert DTO to Domain Model
            //var regionDomainmodel = new Region
            //{
            //    Name = regionrequestDto.Name,
            //    Code = regionrequestDto.Code,
            //    RegionImageUrl = regionrequestDto.RegionImageUrl
            //};

           
                var regionDomainmodel = mapper.Map<Region>(regionrequestDto);

                //Use Domain Model to create region
                regionDomainmodel = await regionRepository.CreateAsync(regionDomainmodel);

                //Map Domain model back to the DTO
                //var regionDto = new RegionsDto
                //{
                //    Id=regionDomainmodel.Id,
                //    Name=regionrequestDto.Name,
                //    Code=regionrequestDto.Code,
                //    RegionImageUrl = regionrequestDto.RegionImageUrl
                //};

                var regionDto = mapper.Map<RegionsDto>(regionDomainmodel);

                return CreatedAtAction(nameof(GetById), new { id = regionDto.Id }, regionDto);

           
        }

        //Update a Region
        //PUT:https://localhost:7111/api/Regions{id}
        [HttpPut]
        [Route("{id:Guid}")]
        [ValidateModel]
        //[Authorize(Roles = "Writer")]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateRegionRequestDto updateRegionRequestDto)
        {

            
                //var regionDomainmodel = new Region
                //{
                //    Code = updateRegionRequestDto.Code,
                //    Name = updateRegionRequestDto.Name,
                //    RegionImageUrl = updateRegionRequestDto.RegionImageUrl

                //};

                var regionDomainmodel = mapper.Map<Region>(updateRegionRequestDto);

                //Check region ia exist
                var updatedregion = await regionRepository.UpdateAsync(id, regionDomainmodel);

                if (updatedregion == null)
                {
                    return NotFound();
                }

                //var regionDto = new RegionsDto
                //{
                //    Id = updatedregion.Id,
                //    Code = updatedregion.Code,
                //    Name = updatedregion.Name,
                //    RegionImageUrl = updatedregion.RegionImageUrl
                //};

                //var regionDto=mapper.Map<RegionsDto>(updatedregion);

                return Ok(mapper.Map<RegionsDto>(updatedregion));
           
        }

        //Delete a Region
        //DELETE:https://localhost:7111/api/Region/{id}
        [HttpDelete]
        [Route("{id:Guid}")]
        //[Authorize(Roles = "Writer")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            //Check region is exist
            var regionDomainModel = await regionRepository.DeleteAsync(id);

            if(regionDomainModel == null)
            {
                return NotFound();
            }

            //var regionDto = new RegionsDto
            //{
            //    Id = regionDomainModel.Id,
            //    Code = regionDomainModel.Code,
            //    Name = regionDomainModel.Name,
            //    RegionImageUrl = regionDomainModel.RegionImageUrl
            //};
            return Ok(mapper.Map<RegionsDto>(regionDomainModel));    
        }

    }
}
