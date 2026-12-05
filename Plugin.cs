using MediaBrowser.Common.Configuration;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Controller.Library;
using MediaBrowser.Model.Plugins;
using MediaBrowser.Model.Serialization;
using Microsoft.Extensions.Logging;
using SubfolderLibrarySync.Configuration;

namespace SubfolderLibrarySync;

public class Plugin : BasePlugin<PluginConfiguration>, IHasWebPages, IDisposable
{
    private readonly ILibraryManager _libraryManager;
    private readonly ILogger<Plugin> _logger;
    private FileSystemWatcher? _watcher;
    private string? _watchedPath;
    private Timer? _debounceTimer;

    public Plugin(
        IApplicationPaths applicationPaths,
        IXmlSerializer xmlSerializer,
        ILibraryManager libraryManager,
        ILogger<Plugin> logger)
        : base(applicationPaths, xmlSerializer)
    {
        Instance = this;
        _libraryManager = libraryManager;
        _logger = logger;

        ConfigureWatcher();
        ConfigurationChanged += (_, _) => ConfigureWatcher();
    }

    public override string Name => "Folder Management";
    public override Guid Id => Guid.Parse("a8f3b2c1-9d4e-4f7a-8b1c-2e5d6f7a8b9c");
    public static Plugin? Instance { get; private set; }

    public IEnumerable<PluginPageInfo> GetPages()
    {
        return new[]
        {
            new PluginPageInfo
            {
                Name = Name,
                EmbeddedResourcePath = $"{GetType().Namespace}.Configuration.configPage.html"
            }
        };
    }

    private void ConfigureWatcher()
    {
        var config = Configuration;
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
        _watcher.Deleted += OnFolderChanged;
        _watcher.Renamed += OnFolderChanged;
        _logger.LogInformation("Folder Management watching directory: {Path}", _watchedPath);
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

    public void Dispose()
    {
        StopWatcher();
        _debounceTimer?.Dispose();
        GC.SuppressFinalize(this);
    }
}

