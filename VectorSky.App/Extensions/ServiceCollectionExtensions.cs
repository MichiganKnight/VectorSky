using System.Net;
using Microsoft.Extensions.Options;
using VectorSky.App.Cache;
using VectorSky.App.Config;
using VectorSky.App.Integrations.LibreWxr;
using VectorSky.App.Integrations.OpenMeteo;
using VectorSky.App.Mapping;
using VectorSky.App.Models.AircraftInfo;
using VectorSky.App.Services;
using VectorSky.App.Services.AircraftInfo;

namespace VectorSky.App.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static void AddVectorSkyServices(this IServiceCollection services, IConfiguration configuration)
        {
            AddOptions(services, configuration);
            AddCaching(services);
            AddOpenMeteoIntegration(services);
            AddLibreWxrIntegration(services);
            AddApplicationServices(services);
            AddAdsbIntegration(services);
        }

        private static void AddOptions(IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<OpenMeteoOptions>(configuration.GetSection(OpenMeteoOptions.SectionName));
            services.Configure<CacheOptions>(configuration.GetSection(CacheOptions.SectionName));
            services.Configure<LocationOptions>(configuration.GetSection(LocationOptions.SectionName));
            services.Configure<LibreWxrOptions>(configuration.GetSection(LibreWxrOptions.SectionName));
            services.Configure<MapDisplayOptions>(configuration.GetSection(MapDisplayOptions.SectionName));
            services.Configure<AdsbOptions>(configuration.GetSection(AdsbOptions.SectionName));
        }

        private static void AddCaching(IServiceCollection services)
        {
            services.AddMemoryCache();

            services.AddSingleton<ICacheService, MemoryCacheService>();
            services.AddSingleton<RadarTileCache>();
        }

        private static void AddOpenMeteoIntegration(IServiceCollection services)
        {
            services.AddHttpClient<IOpenMeteoGeocodingApiClient, OpenMeteoGeocodingApiClient>((serviceProvider, client) =>
                {
                    OpenMeteoOptions options = serviceProvider.GetRequiredService<IOptions<OpenMeteoOptions>>().Value;

                    ConfigureClient(client, options.GeocodingBaseUrl);
                })
                .ConfigurePrimaryHttpMessageHandler(CreateHttpHandler);

            services.AddHttpClient<IOpenMeteoApiClient, OpenMeteoApiClient>((serviceProvider, client) =>
                {
                    OpenMeteoOptions options = serviceProvider.GetRequiredService<IOptions<OpenMeteoOptions>>().Value;

                    ConfigureClient(client, options.ForecastBaseUrl);
                })
                .ConfigurePrimaryHttpMessageHandler(CreateHttpHandler);
        }
        
        private static void AddLibreWxrIntegration(IServiceCollection services)
        {
            services.AddHttpClient<ILibreWxrApiClient, LibreWxrApiClient>((serviceProvider, client) =>
                {
                    LibreWxrOptions options = serviceProvider.GetRequiredService<IOptions<LibreWxrOptions>>().Value;
                
                    ConfigureClient(client, options.BaseUrl);

                    client.DefaultRequestHeaders.Accept.ParseAdd("image/png");

                    client.MaxResponseContentBufferSize = 2 * 1024 * 1024;
                })
                .ConfigurePrimaryHttpMessageHandler(CreateHttpHandler);
        }

        private static void AddAdsbIntegration(IServiceCollection services)
        {
            services.AddHttpClient("Adsb", (aircraftServices, client) =>
            {
                AdsbOptions options = aircraftServices.GetRequiredService<IOptions<AdsbOptions>>().Value;

                ConfigureClient(client, options.BaseUrl);
            });
        }

        private static void AddApplicationServices(IServiceCollection services)
        {
            services.AddScoped<ISearchViewModelMapper, SearchViewModelMapper>();
            services.AddScoped<IDashboardViewModelMapper, DashboardViewModelMapper>();

            services.AddScoped<ISearchService, SearchService>();
            services.AddScoped<IWeatherService, WeatherService>();
            services.AddScoped<IRadarService, RadarService>();
            services.AddScoped<IRadarTileService, RadarTileService>();

            services.AddSingleton<AircraftService>();
        }

        private static void ConfigureClient(HttpClient client, string baseUrl)
        {
            client.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/");

            client.Timeout = TimeSpan.FromSeconds(15);

            client.DefaultRequestHeaders.Accept.ParseAdd("application/json");
            client.DefaultRequestHeaders.UserAgent.ParseAdd("VectorSky/1.0");
        }

        private static HttpClientHandler CreateHttpHandler()
        {
            return new HttpClientHandler
            {
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate | DecompressionMethods.Brotli
            };
        }
    }
}