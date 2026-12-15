using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MoviesAPI.Controllers.DTOS;
using System.Data;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using MoviesAPI.Controllers.DTOS;
using System.Data;

namespace MoviesAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private readonly IDbConnection _db;

        public MoviesController(IDbConnection db)
        {
            _db = db;
        }

        // GET /api/movies
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Movie>>> GetAllMovies()
        {
            const string sql = @"
                SELECT m.*, c.*
                FROM Movie m
                INNER JOIN catlogs c ON m.catlogsId = m.ID";
            var movies = await _db.QueryAsync<Movie, catlogs, Movie>(
        sql,
        (movie, catlogs) =>
        {
            movie.catlogs = catlogs;
            return movie;
        },
        splitOn: "catlogsId");
            return Ok(movies);
        }
    }
}