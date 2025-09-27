using AutoMapper;
using CairoSteps_Api.Data;
using CairoSteps_Api.Model.Domain;
using CairoSteps_Api.Model.DTO;
using CairoSteps_Api.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Runtime.Intrinsics.Arm;


namespace CairoSteps_Api.Controllers.V1
{
    [Route("api/v{version:apiversion}/Regions")]
    [ApiController]
    [ApiVersion("1.0")]
    public class RegionsController : ControllerBase
    {

        private readonly IMapper mp;
        private readonly IRegionRepository regionRepository;

        public RegionsController(IMapper mp, IRegionRepository regionRepository)
        {

            this.mp = mp;
            this.regionRepository = regionRepository;
        }


        [HttpGet]
        //  [Authorize(Roles = "User,Admin")]
        public async Task<IActionResult> GetAllRegions(int pageNumber = 1, int pageSize = 5)
        {
            return Ok(await regionRepository.GetAllAsync(pageNumber: pageNumber, pageSize: pageSize));
        }

        [HttpGet("{Id}")]
        //  [Authorize(Roles = "User,Admin")]
        public async Task<IActionResult> GetOneRegion(Guid Id)
        {
            var region = await regionRepository.GetOneAsync(x => x.Id == Id);

            if (region == null)
            {
                return BadRequest("This Region is not found");
            }
            return Ok(mp.Map<RegionDto>(region));
        }
        [HttpPost]
        // [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreatRegion(CreatRegionDto dto)
        {
            var region = mp.Map<Region>(dto);
            await regionRepository.CreateAsync(region);
            return Ok(mp.Map<RegionDto>(region));
        }
        [HttpPut("{Id}")]
        //  [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateRegion(Guid Id, UpdateRegionDto dto)
        {
            var region = await regionRepository.GetOneAsync(filter: x => x.Id == Id, Tracked: true);

            if (region == null) return NotFound();
            region = await regionRepository.UpdateByIdAsync(region, dto);
            return Ok(mp.Map<RegionDto>(region));
        }
        [HttpDelete("{Id}")]
        //   [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteRegion(Guid Id)
        {
            var region = await regionRepository.GetOneAsync(filter: x => x.Id == Id, Tracked: true);

            if (region == null) return NotFound();
            region = await regionRepository.DeleteAsync(region);

            return Ok(mp.Map<RegionDto>(region));
        }
    }
}
