using AllTrailsAPI.DTOs;
using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

{
    [Route("api/[controller]")]
    [ApiController]
    public class MovieApi : ControllerBase
    {
        private readonly IDbConnection _db;

        // Constructor
        public MovieApi(IDbConnection db)
        {
            _db = db;
        }

        // GET /api/trails
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Movie>>> GetAllMovies()
        {
            var sql = @"SELECT m.*, c.*
                FROM Movie m
                INNER JOIN catlog c ON m.CatlogsId = c.Id";

        {

            return Ok(Movie);
        }



                return Ok (movies);
        }
    }
}
