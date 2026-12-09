namespace Belin.UI;

using Microsoft.AspNetCore.Http;

/// <summary>
/// Provides extension members for working with Htmx.
/// </summary>
public static class HtmxExtensions {

	extension(HttpRequest request) {
		/// <summary>
		/// Value indicating whether an `HX-Request` header is present on the HTTP request.
		/// </summary>
		public bool IsHtmxRequest => request.Headers.ContainsKey("HX-Request");
	}

	extension(HttpResponse response) {
		/// <summary>
		/// Sets an `HX-Location` header on the HTTP response.
		/// </summary>
		/// <param name="path">The path of the page's location.</param>
		public void SendHtmxLocation(string path) => response.Headers["HX-Location"] = path;
	}
}
