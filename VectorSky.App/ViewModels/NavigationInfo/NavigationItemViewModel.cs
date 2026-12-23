namespace VectorSky.App.ViewModels.NavigationInfo
{
    public sealed class NavigationItemViewModel
    {
        public string Name { get; init; } = string.Empty;
        
        public string Controller { get; init; } = string.Empty;
        public string Action { get; init; } = string.Empty;
        
        public string Icon { get; init; } = string.Empty;
        
        public bool IsActive { get; init; }
    }
}