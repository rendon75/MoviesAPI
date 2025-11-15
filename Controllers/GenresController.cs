using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using MoviesAPI.Entities;

namespace MoviesAPI.Controllers
{
    [Route("api/genres")]
    [ApiController]
    public class GenresController : ControllerBase
    {
        private readonly IRepository _repository;
        private readonly IOutputCacheStore _outputCacheStore;
        private const string cacheTag = "genres";
        private readonly IConfiguration _configuration;

        public GenresController(IRepository repository, IOutputCacheStore outputCacheStore,
        IConfiguration configuration)
        {
            _configuration = configuration;
            _repository = repository;
            _outputCacheStore = outputCacheStore;
        }

        [HttpGet("get-connection-string")]
        public IActionResult GetConnectionString()
        {
            var connectionString = _configuration.GetValue<string>("myConnectionString");
            return Ok(connectionString);
        }

        [HttpGet("all-genres")]
        [HttpGet]
        [HttpGet("/all-of-the-genres")]
        [OutputCache(Tags = [cacheTag])]
        public List<Genre> Get()
        {
            var genres = _repository.GetAllGenres();
            return genres;
        }

        [HttpGet("{id}")]
        [OutputCache(Tags = [cacheTag])]
        public ActionResult<Genre> GetById(int id)
        {

            var genre = _repository.GetById(id);

            if (genre is null)
            {
                return NotFound();
            }

            return genre;
        }

        [HttpGet("{name}")]
        [OutputCache(Tags = [cacheTag])]
        public async Task<ActionResult<Genre>> Get(string name, [FromQuery] int id)
        {
            return new Genre { Id = id, Name = name };
        }

        [HttpPost]
        public async Task<ActionResult<Genre>> Post([FromBody] Genre genre)
        {
            var genreExistsWithSameName = _repository.Exists(genre.Name);
            if (genreExistsWithSameName)
            {
                return BadRequest($"The genre with name {genre.Name} already exists.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest("There is an error with your model");
            }

            _repository.Create(genre);
            await _outputCacheStore.EvictByTagAsync(cacheTag, default);
            return genre;
        }

        [HttpPut]
        public void Put()
        {
        }

        [HttpDelete]
        public void Delete()
        {
        }
    }
}