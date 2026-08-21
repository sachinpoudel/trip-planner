using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TripPlannerApp.Application.Abstractions.Services;
using TripPlannerApp.Domain.Options;
using TripPlannerApp.Infrastructure.External.GoogleMap;

namespace TripPlannerApp.Infrastructure.Services.GoogleMap;

public class GooglePlacesService : IPlacesService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<GooglePlacesService> _logger;
    private readonly GoogleMapSettings _options;

    public GooglePlacesService(
        HttpClient httpClient,
        IOptions<GoogleMapSettings> options,
        ILogger<GooglePlacesService> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<Application.Abstractions.Services.PlaceDetailsResult?> GetPlaceDetailsAsync(
        string placeQuery, CancellationToken cancellationToken = default)
    {
        // Places API (New) uses Text Search for this
        var requestBody = new { textQuery = placeQuery };

        using var request = new HttpRequestMessage(HttpMethod.Post, $"{_options.BaseUrl}places:searchText")
        {
            Content = JsonContent.Create(requestBody)
        };
        request.Headers.Add("X-Goog-Api-Key", _options.ApiKey);
        request.Headers.Add("X-Goog-FieldMask",
            "places.id,places.displayName,places.formattedAddress,places.location,places.rating,places.userRatingCount");

        try
        {
            var response = await _httpClient.SendAsync(request, cancellationToken);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<GooglePlacesResponse>(cancellationToken);
            var place = result?.Places?.FirstOrDefault();
            if (place is null) return null;

            return new Application.Abstractions.Services.PlaceDetailsResult(
                place.Id,
                place.DisplayName.Text,
                place.FormattedAddress,
                place.Location.Latitude,
                place.Location.Longitude,
                place.Rating,
                place.UserRatingCount);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to fetch place details for {Query}", placeQuery);
            return null; // same fail-soft pattern you used for weather
        }
    }

    public async Task<IReadOnlyList<Application.Abstractions.Services.NearbyPlaceResult>> GetNearbyPlacesAsync(
        double latitude, double longitude, string placeType, CancellationToken cancellationToken = default)
    {
        var requestBody = new
        {
            includedTypes = new[] { placeType },
            maxResultCount = 10,
            locationRestriction = new
            {
                circle = new
                {
                    center = new { latitude, longitude },
                    radius = 5000.0
                }
            }
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, $"{_options.BaseUrl}places:searchNearby")
        {
            Content = JsonContent.Create(requestBody)
        };
        request.Headers.Add("X-Goog-Api-Key", _options.ApiKey);
        request.Headers.Add("X-Goog-FieldMask",
            "places.id,places.displayName,places.formattedAddress,places.location,places.rating,places.primaryType");

        try
        {
            var response = await _httpClient.SendAsync(request, cancellationToken);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<GooglePlacesResponse>(cancellationToken);
            if (result?.Places is null) return Array.Empty<NearbyPlaceResult>();

            return result.Places.Select(p => new NearbyPlaceResult(
                p.Id, p.DisplayName.Text, p.FormattedAddress,
                p.Location.Latitude, p.Location.Longitude,
                p.Rating, p.PrimaryType ?? placeType)).ToList();
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to fetch nearby places at {Lat},{Lng}", latitude, longitude);
            return Array.Empty<NearbyPlaceResult>();
        }
    }
}