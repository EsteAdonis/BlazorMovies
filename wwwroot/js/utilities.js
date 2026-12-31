function getCurrentCount() {
	DotNet.invokeMethodAsync("BlazorMovies", "GetCurrentCount")
				.then(result => console.log(`Counting from JS: ${result}`));
}