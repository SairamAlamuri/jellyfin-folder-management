using MediaBrowser.Controller.Library;
using MediaBrowser.Model.Entities;
using MediaBrowser.Model.Configuration;
using MediaBrowser.Model.Tasks;

namespace SubfolderLibrarySync;

public class SyncSubfoldersTask : IScheduledTask
{
    private readonly ILibraryManager _libraryManager;

    public SyncSubfoldersTask(ILibraryManager libraryManager)
    {
        _libraryManager = libraryManager;
    }

    public string Name => "Sync Subfolder Libraries";
    public string Key => "SubfolderLibrarySyncTask";
    public string Description => "Scans the configured parent folder and adds/removes standalone Jellyfin libraries for immediate subfolders.";
    public string Category => "Library";

    public async Task ExecuteAsync(IProgress<double> progress, CancellationToken cancellationToken)
    {
        var config = Plugin.Instance?.Configuration;
        if (config == null || string.IsNullOrWhiteSpace(config.ParentFolderPath) || !Directory.Exists(config.ParentFolderPath))
        {
            progress.Report(100);
            return;
        }

        var parentFullPath = Path.GetFullPath(config.ParentFolderPath).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        var subfolders = Directory.GetDirectories(parentFullPath);
        var virtualFolders = _libraryManager.GetVirtualFolders();

        var collectionType = Enum.TryParse<CollectionTypeOptions>(config.CollectionType, true, out var parsedType)
            ? parsedType
            : CollectionTypeOptions.homevideos;

        if (config.RemoveDeletedLibraries)
        {
            foreach (var vf in virtualFolders.ToList())
            {
                if (vf.Locations == null || vf.Locations.Length == 0) continue;

                var isManagedChild = vf.Locations.All(loc =>
                {
                    var normalizedLoc = Path.GetFullPath(loc).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                    var parentOfLoc = Path.GetDirectoryName(normalizedLoc);
                    return string.Equals(parentOfLoc, parentFullPath, StringComparison.OrdinalIgnoreCase);
                });

                var allMissing = vf.Locations.All(loc => !Directory.Exists(loc));

                if (isManagedChild && allMissing)
                {
                    await _libraryManager.RemoveVirtualFolder(vf.Name, true).ConfigureAwait(false);
                }
            }
            virtualFolders = _libraryManager.GetVirtualFolders();
        }

        var existingNames = new HashSet<string>(
            virtualFolders.Select(v => v.Name),
            StringComparer.OrdinalIgnoreCase);

        if (subfolders.Length == 0)
        {
            progress.Report(100);
            return;
        }

        for (int i = 0; i < subfolders.Length; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var folderPath = subfolders[i];
            var folderName = Path.GetFileName(folderPath);

            if (!string.IsNullOrWhiteSpace(folderName) && !existingNames.Contains(folderName))
            {
                var options = new LibraryOptions();
                await _libraryManager.AddVirtualFolder(folderName, collectionType, options, true).ConfigureAwait(false);
                _libraryManager.AddMediaPath(folderName, new MediaPathInfo(folderPath));
                existingNames.Add(folderName);
            }

            progress.Report((double)(i + 1) / subfolders.Length * 100);
        }
    }

    public IEnumerable<TaskTriggerInfo> GetDefaultTriggers() => Array.Empty<TaskTriggerInfo>();
}
