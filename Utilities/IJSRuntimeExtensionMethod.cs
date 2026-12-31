using Microsoft.JSInterop;

namespace BlazorMovies.Utilities;

public static class IJSRuntimeExtensionMethod
{
	public static async ValueTask<bool> Confirm(this IJSRuntime js, string message)
	{
		try
		{
			return await js.InvokeAsync<bool>("confirm", message);
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.Message);
			return false;
		}
	}
}
