using System.Diagnostics;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.Extensions.Logging;
using MoviesAPI.DTOs;
using MoviesAPI.Entities;

namespace MoviesAPI.Controllers
{
    [Route("api/theaters")]
    [ApiController]
    public class TheatersController : CustomBaseController
    {
        private readonly ApplicationDbContext context;
        private readonly IMapper mapper;
        private readonly IOutputCacheStore outputCacheStore;
        private const string cacheTag = "Theaters";

        public TheatersController(ApplicationDbContext context, IMapper mapper,
            IOutputCacheStore outputCacheStore)
            : base(context, mapper, outputCacheStore, cacheTag)
        {
            this.context = context;
            this.mapper = mapper;
            this.outputCacheStore = outputCacheStore;
        }

        [HttpGet]   
        [OutputCache(Tags = [cacheTag])]
        public async Task<List<TheaterDTO>> Get([FromQuery] PaginationDTO paginationDTO)
        {
            return await Get<Theater, TheaterDTO>(paginationDTO, g => g.Name);
        }

        [HttpGet("{id:int}", Name="GetTheaterById")]
        [OutputCache(Tags = [cacheTag])]
        public async Task<ActionResult<TheaterDTO>> GetById(int id)
        {
            return await Get<Theater, TheaterDTO>(id);
        }

        /* [HttpGet("{name}")]
        [OutputCache(Tags = [cacheTag])]
        public async Task<ActionResult<Theater>> Get(string name, [FromQuery] int id)
        {
            return new Theater { Id = id, Name = name };
        } */

        [HttpPost]
        public async Task<CreatedAtRouteResult> Post([FromBody] TheaterCreationDTO theaterCreationDTO)
        {
            return await Post<TheaterCreationDTO, Theater, TheaterDTO>(theaterCreationDTO, routeName: "GetTheaterById");
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Put(int id, [FromBody] TheaterCreationDTO theaterCreationDTO)
        {
            return await Put<TheaterCreationDTO, Theater>(id, theaterCreationDTO);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            return await Delete<Theater>(id);
        }
    }
}