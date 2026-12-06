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

    public string Name => "Sync Subfolder Libraries";
    public string Key => "SubfolderLibrarySyncTask";
    public string Description => "Scans the configured parent folder for new subfolders and cleans up any Jellyfin libraries whose folders no longer exist on disk.";
    public string Category => "Library";

    public async Task ExecuteAsync(IProgress<double> progress, CancellationToken cancellationToken)
    {
        var config = Plugin.Instance?.Configuration;
        if (config == null)
        {
            progress.Report(100);
            return;
        }

        var virtualFolders = _libraryManager.GetVirtualFolders();

        if (config.RemoveDeletedLibraries)
        {
            foreach (var vf in virtualFolders.ToList())
            {
                if (vf.Locations == null || vf.Locations.Length == 0) continue;

                var allMissing = vf.Locations.All(loc => !Directory.Exists(loc));

                if (allMissing)
                {
                    await _libraryManager.RemoveVirtualFolder(vf.Name, true).ConfigureAwait(false);
                }
            }
            virtualFolders = _libraryManager.GetVirtualFolders();
        }

        if (string.IsNullOrWhiteSpace(config.ParentFolderPath) || !Directory.Exists(config.ParentFolderPath))
        {
            progress.Report(100);
            return;
        }

        var parentFullPath = Path.GetFullPath(config.ParentFolderPath).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        var subfolders = Directory.GetDirectories(parentFullPath);

        var collectionType = Enum.TryParse<CollectionTypeOptions>(config.CollectionType, true, out var parsedType)
            ? parsedType
            : CollectionTypeOptions.homevideos;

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
