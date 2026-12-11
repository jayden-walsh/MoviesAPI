using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using MoviesAPI.Controllers.DTOS;
using System.ComponentModel.DataAnnotations;

namespace AllTrailsAPI.DTOs
{
    public class Review
    {
        public int Id { get; set; } // pk
        
        public string user { get; set; }

        public string title { get; set; }


    
    }
}