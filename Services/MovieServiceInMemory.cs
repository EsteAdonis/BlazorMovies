using BlazorMovies.Entities;

namespace BlazorMovies.Services;

public class MovieServiceInMemory : IMoveService
{
	public void AddMovie(Movie movie)
	{
		throw new NotImplementedException();
	}

	public Movie GetMovieById(int Id)
	{
		throw new NotImplementedException();
	}

	public List<Movie> GetMovies(bool InTheaters)
	{
		if (InTheaters)
		return
			[
				new Movie { Id = 1,Name = "Captian America: Brave new World", ReleaseDate = new DateTime(2025, 2, 14)},
				new Movie { Id = 2,Name = "Mission Imposible - Dead Reckoning Part Two", ReleaseDate = new DateTime(2025, 5, 23)},
				new Movie { Id = 3,Name = "M3GAN 2 ", ReleaseDate = new DateTime(2026, 1, 6)}
			];
		else  // UpcomingReleases
		{
			return
				[
					new Movie { Id = 1,Name = "Avangers: Secret Wars", ReleaseDate = new DateTime(2025, 2, 14)},
					new Movie { Id = 2,Name = "The Batman - Part II", ReleaseDate = new DateTime(2025, 5, 23)},
					new Movie { Id = 3,Name = "Dooms Day", ReleaseDate = new DateTime(2026, 1, 6)}
				];
		}
	}
}
