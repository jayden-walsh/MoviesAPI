namespace MoviesAPI.Controllers.DTOS
{
    public class Movie
    {
        public int ID {  get; set; }

        public int CatlogsId { get; set; }

        public string Title { get; set; }//

        public string Rating { get; set; }

        public string Description { get; set;  }

        public string ImageUrl { get; set; }
        public catlogs? catlogs { get; set; }

    }
}
