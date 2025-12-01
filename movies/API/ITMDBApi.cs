namespace movies.API;

public interface ITMDBApi
{
    string AccessToken { get; set; }
    PopularMoviesDto GetPopularMovies();
    MovieDto? GetMovie(int id);
    List<Comment> GetComments(int id);
    void AddComment(Comment comment);
}
