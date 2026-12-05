using MediaBrowser.Controller.Library;
using MediaBrowser.Model.Configuration;
using MediaBrowser.Model.Entities;
using MediaBrowser.Model.Tasks;

namespace SubfolderLibrarySync;

public class SyncSubfoldersTask : IScheduledTask
{
    private readonly ILibraryManager _libraryManager;

    public SyncSubfoldersTask(ILibraryManager libraryManager)
    {
        _libraryManager = libraryManager;
    }

    public string Name => "Sync Subfolders as Separate Libraries";
    public string Key => "SubfolderLibrarySyncTask";
    public string Description => "Creates a separate Jellyfin library for every immediate subfolder.";
    public string Category => "Library";

    public IEnumerable<TaskTriggerInfo> GetDefaultTriggers() => Array.Empty<TaskTriggerInfo>();

    public async Task ExecuteAsync(IProgress<double> progress, CancellationToken cancellationToken)
    {
        var config = Plugin.Instance?.Configuration;
        if (config == null || !Directory.Exists(config.ParentFolderPath)) return;

        var existingNames = _libraryManager.GetVirtualFolders()
            .Select(v => v.Name)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var subdirs = Directory.GetDirectories(config.ParentFolderPath);
        CollectionTypeOptions? type = Enum.TryParse<CollectionTypeOptions>(config.CollectionType, true, out var parsed)
            ? parsed
            : CollectionTypeOptions.homevideos;

        for (int i = 0; i < subdirs.Length; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var dirPath = subdirs[i];
            var folderName = Path.GetFileName(dirPath);

            if (!existingNames.Contains(folderName))
            {
                var options = new LibraryOptions
                {
                    PathInfos = new[] { new MediaPathInfo(dirPath) }
                };
                await _libraryManager.AddVirtualFolder(folderName, type, options, false).ConfigureAwait(false);
            }
            progress.Report((double)(i + 1) / subdirs.Length * 100);
        }

        await _libraryManager.ValidateMediaLibrary(new Progress<double>(), cancellationToken).ConfigureAwait(false);
    }
}
