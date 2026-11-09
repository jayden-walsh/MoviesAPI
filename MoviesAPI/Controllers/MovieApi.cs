using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using MoviesAPI.Controllers.DTOS;
using System.Data;

namespace MoviesAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MovieApi : ControllerBase
    {

        private readonly IDbConnection _db;


      
        //constuer 
        public MovieApi(IDbConnection db)
        {
            //services gose in here
            _db = db;

        }

        //GET API

        [HttpGet]
        public async Task<ActionResult <IEnumerable<MovieApi>>> GETALLMovies()
        {
            var sql = "SELECT * FROM Movies";

            var movies = await _db.QueryAsync<Movies , Gernre , Movies>(sql
                
                (Movies,Gernre) =>
            {
                Movies.Catgeroy
            });// fetch class,class, output


            

                return Ok (movies);
        }
    }
}
