using MediaBrowser.Model.Plugins;

namespace SubfolderLibrarySync.Configuration;

public class PluginConfiguration : BasePluginConfiguration
{
    public string ParentFolderPath { get; set; } = @"D:\Media\Subfolders";
    public string CollectionType { get; set; } = "homevideos";
    public bool EnableAutoSync { get; set; } = true;
    public bool RemoveDeletedLibraries { get; set; } = false;
}
