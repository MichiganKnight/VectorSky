namespace VectorSky.App.ViewModels.SearchInfo
{
    public sealed class SearchSuggestionsViewModel
    {
        public string Query { get; init; } = string.Empty;

        public IReadOnlyList<LocationViewModel> Results { get; init; } = [];

        public bool HasResults => Results.Count > 0;
    }
}