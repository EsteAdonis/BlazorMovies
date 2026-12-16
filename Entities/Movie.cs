namespace BlazorMovies.Entities;

public class Movie
{
	public int Id { get; set; }
	public required string Name { get; set; }
	public DateTime  ReleaseDate { get; set; }
}
