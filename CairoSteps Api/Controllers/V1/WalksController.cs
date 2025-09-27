using AutoMapper;
using CairoSteps_Api.Data;
using CairoSteps_Api.Model.Domain;
using CairoSteps_Api.Model.DTO;
using CairoSteps_Api.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CairoSteps_Api.Controllers.V1
{
    [Route("api/[controller]")]
    [ApiController]
    public class WalksController : ControllerBase
    {
        private readonly IWalkRepository walkRepository;
        private readonly IRegionRepository regionRepository;
        private readonly IDifficultyRepository difficultyRepository;
        private readonly IMapper mp;

        public WalksController(IWalkRepository walkRepository, IRegionRepository regionRepository, IDifficultyRepository difficultyRepository, IMapper mp)
        {
            this.walkRepository = walkRepository;
            this.regionRepository = regionRepository;
            this.difficultyRepository = difficultyRepository;
            this.mp = mp;
        }

        [HttpGet]
        // [Authorize(Roles = "User,Admin")]

        public async Task<IActionResult> GetAllWalks([FromQuery] int? len, int pageNumber = 1, int pageSize = 10)
        {
            if (len == null)
            {
                var walks = await walkRepository.GetAllAsync(pageNumber: pageNumber, pageSize: pageSize);
                return Ok(mp.Map<List<WalkDto>>(walks));
            }
            else
            {
                var walks = await walkRepository.GetAllAsync(x => x.LengthInKm >= len, pageNumber: pageNumber, pageSize: pageSize);
                return Ok(mp.Map<List<WalkDto>>(walks));
            }
        }
        [HttpGet("{Id}")]
        //  [Authorize(Roles = "User,Admin")]
        public async Task<IActionResult> GetOneWalk(Guid Id)
        {
            var walk = await walkRepository.GetOneAsync(x => x.Id == Id);
            if (walk == null)
            {
                return BadRequest("This walk not Exist");
            }
            return Ok(mp.Map<WalkDto>(walk));
        }
        [HttpPost]
        // [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateWalk(CreateWalkDto dto)
        {
            if (await regionRepository.GetOneAsync(x => x.Id == dto.RegionId) == null)
            {
                return BadRequest("This Region Id is not Exist!");
            }
            if (await difficultyRepository.GetOneAsync(x => x.Id == dto.DifficultyId) == null)
            {
                return BadRequest("This Difficulty Id is not Exist!");
            }
            var walk = mp.Map<Walk>(dto);
            walk = await walkRepository.CreateAsync(walk);
            return Ok(mp.Map<WalkDto>(walk));
        }
        [HttpDelete("{Id}")]
        //   [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteOneWalk(Guid Id)
        {
            var walk = await walkRepository.GetOneAsync(x => x.Id == Id, Tracked: true);
            if (walk == null)
            {
                return BadRequest("This Walk not exist!");
            }
            walk = await walkRepository.DeleteAsync(walk);
            return Ok(mp.Map<WalkDto>(walk));
        }
        [HttpPut("{Id}")]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateOneWalk(Guid Id, UpdateWalkDto dto)
        {
            if (await regionRepository.GetOneAsync(x => x.Id == dto.RegionId) == null)
            {
                return BadRequest("This Region Id is not Exist!");
            }
            if (await difficultyRepository.GetOneAsync(x => x.Id == dto.DifficultyId) == null)
            {
                return BadRequest("This Difficulty Id is not Exist!");
            }
            var walk = await walkRepository.GetOneAsync(x => x.Id == Id, Tracked: true);
            if (walk == null)
            {
                return BadRequest("This Walk not exist!");
            }
            walk = await walkRepository.UpdateAsync(dto, walk);
            return Ok(mp.Map<WalkDto>(walk));
        }
    }
}
