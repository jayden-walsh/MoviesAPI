using AllTrailsAPI.DTOs;
using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using MoviesAPI.Controllers.DTOS;
using System.Data;

namespace MovieAPI.Controllers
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

            // Fetch all trails from database. <Table 1, Table 2, Output>
            var Movie = await _db.QueryAsync<Movie, catlogs, Movie>(
                sql,
                (Movie, Catlogs) =>
                {
                    // function is called for each row in the result set.
                    Movie.CatlogsId = Catlogs.Id;
                    return Movie;
                },
                splitOn: "Id"); // indicates where to split the result set into Trail and Category objects. The first column of the next table.

            return Ok(Movie);
        }

        // GET /api/trails/{id}
      
        //

        /*
         SELECT t.*, c.*, r.*, u.*
        FROM Trail t
        INNER JOIN Category c ON t.CategoryId = c.Id
        LEFT OUTER JOIN HikerReview r on t.Id = r.TrailId
        LEFT OUTER JOIN UserSnapshot u ON r.CreatedBy = u.UserId
        WHERE t.Id = 4002
        */

    }
}