using MediaBrowser.Controller.Library;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace SubfolderLibrarySync;

public class FolderWatcherService : IHostedService, IDisposable
{
    private readonly ILibraryManager _libraryManager;
    private readonly ILogger<FolderWatcherService> _logger;
    private FileSystemWatcher? _watcher;
    private string? _watchedPath;
    private Timer? _debounceTimer;

    public FolderWatcherService(ILibraryManager libraryManager, ILogger<FolderWatcherService> logger)
    {
        _libraryManager = libraryManager;
        _logger = logger;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        ConfigureWatcher();
        if (Plugin.Instance != null)
        {
            Plugin.Instance.ConfigurationChanged += (_, _) => ConfigureWatcher();
        }
        return Task.CompletedTask;
    }

    private void ConfigureWatcher()
    {
        var config = Plugin.Instance?.Configuration;
        if (config == null || !config.EnableAutoSync || string.IsNullOrWhiteSpace(config.ParentFolderPath) || !Directory.Exists(config.ParentFolderPath))
        {
            StopWatcher();
            return;
        }

        if (_watcher != null && string.Equals(_watchedPath, config.ParentFolderPath, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        StopWatcher();

        _watchedPath = config.ParentFolderPath;
        _watcher = new FileSystemWatcher(_watchedPath)
        {
            NotifyFilter = NotifyFilters.DirectoryName,
            IncludeSubdirectories = false,
            EnableRaisingEvents = true
        };

        _watcher.Created += OnFolderChanged;
        _watcher.Renamed += OnFolderChanged;
        _logger.LogInformation("Subfolder Library Sync watching directory: {Path}", _watchedPath);
    }

    private void OnFolderChanged(object sender, FileSystemEventArgs e)
    {
        _debounceTimer?.Dispose();
        _debounceTimer = new Timer(async _ =>
        {
            try
            {
                var task = new SyncSubfoldersTask(_libraryManager);
                await task.ExecuteAsync(new Progress<double>(), CancellationToken.None).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Auto-sync failed after detecting folder change in {Path}", _watchedPath);
            }
        }, null, TimeSpan.FromSeconds(3), Timeout.InfiniteTimeSpan);
    }

    private void StopWatcher()
    {
        if (_watcher != null)
        {
            _watcher.EnableRaisingEvents = false;
            _watcher.Dispose();
            _watcher = null;
            _watchedPath = null;
        }
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        StopWatcher();
        _debounceTimer?.Dispose();
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        StopWatcher();
        _debounceTimer?.Dispose();
    }
}
