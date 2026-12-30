using BlazorMovies.Entities;

namespace BlazorMovies.Services;

public interface IMoveService
{
	List<Movie> GetMovies(bool InTheaters);
	Movie	GetMovieById(int Id);
	void AddMovie(Movie movie);
}
