//using AllTrailsAPI.DTOs;
//using System.Text.Json.Serialization;

//namespace MoviesAPI.Controllers.DTOS
//{
//    public class Movies
//    {

//        public int Id { get; set; }

//        public string Title { get; set; } = string.Empty;

//        public string Description { get; set; } = string.Empty;// A small description for the movie

//        public string Genre { get; set; } = string.Empty;

//        public int Runtime { get; set; }// Movie's runtime

//        public DateTime Releases { get; set; } = DateTime.Now;// The date the movie came out

//        public string ImageUrl { get; set; } = string.Empty;//for the image

//        public int CatgeroyID { get; set; }

//        public int Catgeroy { get; set; }

//        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
//        public List<Review> Reviews { get; set; } = null!;
       
//    }
//}
