namespace MovieApp;

public class MovieList{

    private List<Movie> movies = new List<Movie>();
    public int Count{
        get {return movies.Count;}
    }

    public void Add(Movie movie){
        movies.Add(movie);
    }
}